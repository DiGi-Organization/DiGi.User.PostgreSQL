using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously reads whether an account may write shared data.
        /// <para>Denies by default: an account that does not exist, a value nobody knows, a database whose users table predates the column, and a database that cannot be reached each answer false, so the read never answers yes when the value cannot be established.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the account may write shared data; otherwise, false.</returns>
        public static async Task<bool> GetSharedDataWriterAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string commandText = $@"
                SELECT shared_data_writer
                FROM {Constants.TableName.User}
                WHERE email = @email;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is bool @bool && @bool;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NpgsqlException)
            {
                // 42703 missing column, 42P01 missing table, 3D000 missing database, a refused connection, a
                // timeout: none of them establishes the value, and none of them may be answered with a yes.
                return false;
            }
        }

        /// <summary>
        /// Asynchronously reads whether an account may write shared data, automatically managing the connection.
        /// <para>A database that cannot be reached answers false rather than throwing, so a broken connection is never mistaken for a yes.</para>
        /// <para>This is the in-process read an in-process caller uses for the same value - the <c>user/shareddatawriter</c> route and the direct GIS write routes - so no second, more permissive reading of it is written beside this one.</para>
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the account may write shared data; otherwise, false.</returns>
        public async Task<bool> GetSharedDataWriterAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            try
            {
                await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
                if (npgsqlConnection is null)
                {
                    return false;
                }

                await npgsqlConnection.OpenAsync(cancellationToken);
                return await GetSharedDataWriterAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NpgsqlException)
            {
                // Failing to open the connection is itself a database error: 3D000 for a database that does not
                // exist, a refused socket for a server that is down. The read still answers false.
                return false;
            }
        }

        /// <summary>
        /// Asynchronously reads whether an account may write shared data.
        /// <para>Denies by default: an account that does not exist, a value nobody knows, a database whose users table predates the column, and a database that cannot be reached each answer false, so the read never answers yes when the value cannot be established.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="id">The id of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the account may write shared data; otherwise, false.</returns>
        public static async Task<bool> GetSharedDataWriterAsync(NpgsqlConnection? npgsqlConnection, int id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || id <= 0)
            {
                return false;
            }

            string commandText = $@"
                SELECT shared_data_writer
                FROM {Constants.TableName.User}
                WHERE id = @id;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Integer) { Value = id });

                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is bool @bool && @bool;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NpgsqlException)
            {
                // 42703 missing column, 42P01 missing table, 3D000 missing database, a refused connection, a
                // timeout: none of them establishes the value, and none of them may be answered with a yes.
                return false;
            }
        }

        /// <summary>
        /// Asynchronously reads whether an account may write shared data, automatically managing the connection.
        /// <para>A database that cannot be reached answers false rather than throwing, so a broken connection is never mistaken for a yes.</para>
        /// </summary>
        /// <param name="id">The id of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the account may write shared data; otherwise, false.</returns>
        public async Task<bool> GetSharedDataWriterAsync(int id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            try
            {
                await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
                if (npgsqlConnection is null)
                {
                    return false;
                }

                await npgsqlConnection.OpenAsync(cancellationToken);
                return await GetSharedDataWriterAsync(npgsqlConnection, id, commandTimeout, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (NpgsqlException)
            {
                // Failing to open the connection is itself a database error: 3D000 for a database that does not
                // exist, a refused socket for a server that is down. The read still answers false.
                return false;
            }
        }

        /// <summary>
        /// Asynchronously sets whether an existing account may write shared data, leaving every other column as it is.
        /// <para>Only <c>shared_data_writer</c> and the row's own <c>updated_at</c> stamp are written, so a concurrent change to any other column cannot be undone by this write.</para>
        /// <para>Every successful change is written to the server log with the account and the time.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="sharedDataWriter">True when the account may write shared data; otherwise, false.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an existing account was changed; otherwise, false.</returns>
        public static async Task<bool> SetSharedDataWriterAsync(NpgsqlConnection? npgsqlConnection, string? email, bool sharedDataWriter, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            if (!await CreateTableAsync(npgsqlConnection, commandTimeout, cancellationToken))
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.User}
                SET shared_data_writer = @shared_data_writer,
                    updated_at = now()
                WHERE email = @email;";

            // No catch around the statement: a failure here is the reason the account was not changed, and a bare
            // false would be indistinguishable from "no such account" - the same reason Create.TableAsync_User lets
            // its DDL failures propagate instead of naming nothing.
            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("shared_data_writer", NpgsqlDbType.Boolean) { Value = sharedDataWriter });

            bool result = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0;
            if (result)
            {
                Serilog.Modify.Log("{Method}: shared data writer set to {SharedDataWriter} for {Email}", nameof(SetSharedDataWriterAsync), sharedDataWriter, email);
            }

            return result;
        }

        /// <summary>
        /// Asynchronously sets whether an existing account may write shared data, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="sharedDataWriter">True when the account may write shared data; otherwise, false.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an existing account was changed; otherwise, false.</returns>
        public async Task<bool> SetSharedDataWriterAsync(string? email, bool sharedDataWriter, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetSharedDataWriterAsync(npgsqlConnection, email, sharedDataWriter, commandTimeout, cancellationToken);
        }
    }
}