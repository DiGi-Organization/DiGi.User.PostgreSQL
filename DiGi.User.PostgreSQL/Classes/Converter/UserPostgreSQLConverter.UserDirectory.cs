using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously reads the identifier of the account with an e-mail, matched as <see cref="GetUserByEmailAsync(Npgsql.NpgsqlConnection?, string?, int, CancellationToken)"/> matches it.
        /// <para>A missing users table answers null. Every other database error is thrown, because a timeout, a dead connection or a permission problem says nothing about the account.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; the read never creates or migrates the users table.</param>
        /// <param name="email">The e-mail of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The identifier of the account, or null when there is no such account, no connection, a blank e-mail or no users table.</returns>
        public static async Task<int?> GetUserIdByEmailAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                SELECT id
                FROM {TableName}
                WHERE email = @email
                LIMIT 1;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                object? result = await npgsqlCommand.ExecuteScalarAsync(cancellationToken);
                if (result is null || result is DBNull)
                {
                    return null;
                }

                return (int)result;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }

        /// <summary>
        /// Asynchronously reads the identifier of the account with an e-mail, managing the connection.
        /// <para>A missing users table answers null. Every other database error is thrown, a database that does not exist included.</para>
        /// </summary>
        /// <param name="email">The e-mail of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The identifier of the account, or null when there is no such account, no connection data, a blank e-mail or no users table.</returns>
        public async Task<int?> GetUserIdByEmailAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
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
            return await GetUserIdByEmailAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously reads which of the given identifiers exist as accounts, on an open connection, in batches.
        /// <para>The answer is three-valued and the difference matters. An empty list is a read result: none of the
        /// identifiers exists. <see langword="null"/> means the read could not be made at all - no connection, no
        /// identifiers, a batch size that is not positive, or a users table that was never migrated. A caller that
        /// deletes the data of accounts reported missing has to keep the two apart, so a failed read is never
        /// published as an empty list, and a batch that fails after earlier batches succeeded discards them too.</para>
        /// <para>Only the missing table is answered with <see langword="null"/>; every other database error is
        /// thrown, because a timeout, a dead connection or a permission problem says nothing about the accounts.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; the read never creates or migrates the users table.</param>
        /// <param name="ids">The identifiers to look for; duplicates are read once.</param>
        /// <param name="batchSize">The number of identifiers per statement. A value of 0 or less makes the read impossible.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>The identifiers that exist as accounts, in the order they were read; an empty list when none of them does; <see langword="null"/> when the read could not be made.</returns>
        public static async Task<List<int>?> GetExistingUserIdsAsync(NpgsqlConnection? npgsqlConnection, IEnumerable<int>? ids, int batchSize = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || ids is null || batchSize <= 0)
            {
                return null;
            }

            int[] ids_Distinct = [.. ids.Distinct()];
            if (ids_Distinct.Length == 0)
            {
                return [];
            }

            List<int> result = [];

            try
            {
                for (int i = 0; i < ids_Distinct.Length; i += batchSize)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    int[] ids_Batch = [.. ids_Distinct.Skip(i).Take(batchSize)];

                    string commandText = $@"
                        SELECT id
                        FROM {TableName}
                        WHERE id = ANY(@ids);";

                    await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = ids_Batch });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        result.Add(npgsqlDataReader.GetInt32(0));
                    }
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }

            return result;
        }

        /// <summary>
        /// Asynchronously reads which of the given identifiers exist as accounts, automatically managing the connection.
        /// <para>An empty list is a read result: none of the identifiers exists. <see langword="null"/> means the
        /// read could not be made - no connection data, no identifiers, a batch size that is not positive, or no
        /// users table - and a caller that deletes the data of accounts reported missing has to keep the two apart.</para>
        /// </summary>
        /// <param name="ids">The identifiers to look for; duplicates are read once.</param>
        /// <param name="batchSize">The number of identifiers per statement. A value of 0 or less makes the read impossible.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>The identifiers that exist as accounts; an empty list when none of them does; <see langword="null"/> when the read could not be made.</returns>
        public async Task<List<int>?> GetExistingUserIdsAsync(IEnumerable<int>? ids, int batchSize = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (ids is null || batchSize <= 0)
            {
                return null;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetExistingUserIdsAsync(npgsqlConnection, ids, batchSize, commandTimeout, cancellationToken);
        }
    }
}