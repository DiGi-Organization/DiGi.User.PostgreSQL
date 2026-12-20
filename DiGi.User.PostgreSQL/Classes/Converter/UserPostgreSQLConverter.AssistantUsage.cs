using DiGi.User.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    using AssistantUsage = User.Classes.AssistantUsage;

    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously adds messages and tokens to an account's assistant usage of today and answers with the totals of that day, in one statement: the day's row is inserted when it is missing, with the added numbers as the totals, and added to when it exists. A missing row counts as 0.
        /// <para>Own models and the operator's models are counted in separate rows (<paramref name="ownModel"/>), so a limit on one kind is not spent by the other. The day is today in UTC. A negative number is refused, so nobody can win room with it.</para>
        /// <para>After a successful add, rows older than <see cref="Constants.AssistantUsage.RetentionDays"/> days are removed, so the table stays bounded without a scheduled sweep. Two adds at the same moment are both counted: the insert-or-add takes the row lock of the day and adds the second one on top of the first.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="ownModel">True for a model the user connected and pays for; false for the operator's models.</param>
        /// <param name="messages">The messages to add; negative numbers are refused.</param>
        /// <param name="tokens">The tokens to add; negative numbers are refused.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>The totals of today for that kind of model, or null when nothing was added: an argument was missing, a number was negative, or the account does not exist.</returns>
        public static async Task<AssistantUsage?> AddAssistantUsageAsync(NpgsqlConnection? npgsqlConnection, string? email, bool ownModel, int messages, long tokens, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || messages < 0 || tokens < 0)
            {
                return null;
            }

            if (!await npgsqlConnection.TableAsync_AssistantUsage(commandTimeout, cancellationToken))
            {
                return null;
            }

            // One statement: the insert-or-add and the totals it answers with cannot disagree, and a concurrent
            // add waits on the row lock rather than losing a count.
            string commandText = $@"
                INSERT INTO {Constants.TableName.AssistantUsage} (user_id, day, own_model, messages, tokens)
                SELECT u.id, (now() AT TIME ZONE 'utc')::date, @own_model, @messages, @tokens
                FROM {Constants.TableName.User} u
                WHERE u.email = @email
                ON CONFLICT (user_id, day, own_model) DO UPDATE
                SET messages = {Constants.TableName.AssistantUsage}.messages + EXCLUDED.messages,
                    tokens = {Constants.TableName.AssistantUsage}.tokens + EXCLUDED.tokens
                RETURNING day, own_model, messages, tokens;";

            AssistantUsage? result;
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("own_model", NpgsqlDbType.Boolean) { Value = ownModel });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("messages", NpgsqlDbType.Integer) { Value = messages });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("tokens", NpgsqlDbType.Bigint) { Value = tokens });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                result = ReadAssistantUsage(npgsqlDataReader);
            }

            await DeleteOldAssistantUsageAsync(npgsqlConnection, commandTimeout, cancellationToken);
            return result;
        }

        /// <summary>
        /// Asynchronously adds messages and tokens to the account's assistant usage of today and answers with the totals of that day, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="ownModel">True for a model the user connected and pays for; false for the operator's models.</param>
        /// <param name="messages">The messages to add; negative numbers are refused.</param>
        /// <param name="tokens">The tokens to add; negative numbers are refused.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>The totals of today for that kind of model, or null when nothing was added.</returns>
        public async Task<AssistantUsage?> AddAssistantUsageAsync(string? email, bool ownModel, int messages, long tokens, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email) || messages < 0 || tokens < 0)
            {
                return null;
            }

            // The database itself, not just the table: a connection to an absent database fails to open before any
            // statement runs, so this is the only place a write path can bring one into existence.
            if (!await CreateDatabaseAsync())
            {
                return null;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await AddAssistantUsageAsync(npgsqlConnection, email, ownModel, messages, tokens, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously reads the account's assistant usage of today, for one kind of model.
        /// <para>A missing row counts as 0: an account that has not used the assistant today has used no messages and no tokens, and a table that does not exist yet reads as no rows at all. A table that exists but cannot be read is an error to the caller and never a zero, because a count that cannot be reached must refuse the next message rather than open the limit (24 §7 rule 9).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="ownModel">True for a model the user connected and pays for; false for the operator's models.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The totals of today for that kind of model - zero for a missing row - or null when an argument was missing.</returns>
        public static async Task<AssistantUsage?> GetAssistantUsageAsync(NpgsqlConnection? npgsqlConnection, string? email, bool ownModel, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                SELECT day, own_model, messages, tokens
                FROM {Constants.TableName.AssistantUsage}
                WHERE user_id = (SELECT u.id FROM {Constants.TableName.User} u WHERE u.email = @email)
                  AND day = (now() AT TIME ZONE 'utc')::date
                  AND own_model = @own_model;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("own_model", NpgsqlDbType.Boolean) { Value = ownModel });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return ReadAssistantUsage(npgsqlDataReader);
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                // The table does not exist yet: there are no rows to count, and this read creates nothing.
            }

            // Only a row that is absent counts as 0 - and a table that does not exist yet is all rows absent.
            // Anything else that cannot be read has already left this method as its error, so the limit it
            // guards refuses the next message instead of opening it.
            return new AssistantUsage(new DateTimeOffset(DateTime.UtcNow.Date, TimeSpan.Zero), ownModel, 0, 0);
        }

        /// <summary>
        /// Asynchronously reads the account's assistant usage of today, for one kind of model, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="ownModel">True for a model the user connected and pays for; false for the operator's models.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The totals of today for that kind of model, or null when an argument was missing or nothing could be read.</returns>
        public async Task<AssistantUsage?> GetAssistantUsageAsync(string? email, bool ownModel, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetAssistantUsageAsync(npgsqlConnection, email, ownModel, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously removes the assistant usage rows that are older than <see cref="Constants.AssistantUsage.RetentionDays"/> days. Every add runs this, so the table stays bounded without a scheduled sweep; a sweep of its own may run it too.
        /// <para>Rows of the last 90 days are kept, so the counts of a limit that looks back over the day and the hour stay complete. A table that does not exist yet is nothing to sweep and answers 0.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The number of rows removed, or -1 when the connection is null.</returns>
        public static async Task<int> DeleteOldAssistantUsageAsync(NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            string commandText = $@"
                DELETE FROM {Constants.TableName.AssistantUsage}
                WHERE day < (now() AT TIME ZONE 'utc')::date - @retention_days;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("retention_days", NpgsqlDbType.Integer) { Value = Constants.AssistantUsage.RetentionDays });

                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return 0;
            }
        }

        /// <summary>
        /// Asynchronously removes the assistant usage rows that are older than <see cref="Constants.AssistantUsage.RetentionDays"/> days, automatically managing the connection.
        /// </summary>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The number of rows removed, or -1 when no connection could be established.</returns>
        public async Task<int> DeleteOldAssistantUsageAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DeleteOldAssistantUsageAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        private static AssistantUsage ReadAssistantUsage(NpgsqlDataReader npgsqlDataReader)
        {
            DateOnly day = npgsqlDataReader.GetFieldValue<DateOnly>(0);
            return new AssistantUsage(new DateTimeOffset(day.Year, day.Month, day.Day, 0, 0, 0, TimeSpan.Zero), npgsqlDataReader.GetBoolean(1), npgsqlDataReader.GetInt32(2), npgsqlDataReader.GetInt64(3));
        }
    }
}
