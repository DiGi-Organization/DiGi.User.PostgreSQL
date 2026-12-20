using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    using AssistantAccess = User.Enums.AssistantAccess;

    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously reads which AI models the DiGi assistants may answer an account with.
        /// <para>Denies by default: an account that does not exist, a value nobody knows, and a database whose users table predates the column each answer <see cref="AssistantAccess.Off"/>. A database that cannot be reached throws, and the caller has to treat that as Off too.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The access; never <see cref="AssistantAccess.Undefined"/>.</returns>
        public static async Task<AssistantAccess> GetAssistantAccessAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return AssistantAccess.Off;
            }

            string commandText = $@"
                SELECT assistant_access
                FROM {Constants.TableName.User}
                WHERE email = @email;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                int? value = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is short @short ? @short : null;
                return User.Query.AssistantAccess(value);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState is PostgresErrorCodes.UndefinedTable or PostgresErrorCodes.UndefinedColumn)
            {
                return AssistantAccess.Off;
            }
        }

        /// <summary>
        /// Asynchronously reads which AI models the DiGi assistants may answer an account with, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The access; <see cref="AssistantAccess.Off"/> when there is no connection data.</returns>
        public async Task<AssistantAccess> GetAssistantAccessAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return AssistantAccess.Off;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetAssistantAccessAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously reads the assistant access of every account as it is stored, ordered by email.
        /// <para>An account nobody has chosen a value for yet answers <see cref="AssistantAccess.Undefined"/>, so the tray can name the accounts still without a value; every other value resolves as the deny-by-default reader does, and a value nobody knows reads as <see cref="AssistantAccess.Off"/>. What decides an account's access is <see cref="GetAssistantAccessAsync(NpgsqlConnection?, string?, int, CancellationToken)"/>, where Undefined counts as Off.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; its users table has to be migrated (<see cref="CreateTableAsync(int, CancellationToken)"/>).</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The emails with their stored access, or null when the connection is null.</returns>
        public static async Task<List<KeyValuePair<string, AssistantAccess>>?> GetAssistantAccessesAsync(NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT email, assistant_access
                FROM {Constants.TableName.User}
                ORDER BY email;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            List<KeyValuePair<string, AssistantAccess>> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                int? value = npgsqlDataReader.IsDBNull(1) ? null : npgsqlDataReader.GetInt16(1);
                result.Add(new KeyValuePair<string, AssistantAccess>(npgsqlDataReader.GetString(0), value is 0 ? AssistantAccess.Undefined : User.Query.AssistantAccess(value)));
            }

            return result;
        }

        /// <summary>
        /// Asynchronously reads the assistant access of every account, automatically managing the connection.
        /// </summary>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The emails with their access, or null when there is no connection data.</returns>
        public async Task<List<KeyValuePair<string, AssistantAccess>>?> GetAssistantAccessesAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetAssistantAccessesAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously sets which AI models the DiGi assistants may answer an existing account with, leaving every other column as it is.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="assistantAccess">The access; <see cref="AssistantAccess.Undefined"/> and unknown values are refused.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an existing account was changed; otherwise, false.</returns>
        public static async Task<bool> SetAssistantAccessAsync(NpgsqlConnection? npgsqlConnection, string? email, AssistantAccess assistantAccess, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || assistantAccess is not (AssistantAccess.Off or AssistantAccess.OwnModels or AssistantAccess.AllModels))
            {
                return false;
            }

            if (!await CreateTableAsync(npgsqlConnection, commandTimeout, cancellationToken))
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.User}
                SET assistant_access = @assistant_access,
                    updated_at = now()
                WHERE email = @email;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("assistant_access", NpgsqlDbType.Smallint) { Value = (short)assistantAccess });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0;
        }

        /// <summary>
        /// Asynchronously sets which AI models the DiGi assistants may answer an existing account with, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="assistantAccess">The access; <see cref="AssistantAccess.Undefined"/> and unknown values are refused.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an existing account was changed; otherwise, false.</returns>
        public async Task<bool> SetAssistantAccessAsync(string? email, AssistantAccess assistantAccess, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetAssistantAccessAsync(npgsqlConnection, email, assistantAccess, commandTimeout, cancellationToken);
        }
    }
}
