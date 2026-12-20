using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously reads when the sessions of an account became valid, by e-mail: a token issued before this
        /// moment is refused. It is the only reading of the column this repository does - the hosts feed it into the
        /// seam of DiGi.WebAPI#7, which does the comparison and decides what a refusal means.
        /// <para>NULL, a missing account and a value nobody knows each answer <see langword="null"/>, and null means
        /// <b>no session is ended</b>: an account that never had a password change keeps every session it has. That is
        /// the meaning the design gives an account without a value (21 §5 point 6), so the answer is never invented here.</para>
        /// <para>A database error propagates rather than being read as null. Null says "no session is ended", and a
        /// caller that cannot reach the row must not be handed that as an answer - it is the caller's to refuse while
        /// the database is unreachable, which is the opposite direction from the fail-closed reads of the write routes.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; its users table has to be migrated (<see cref="CreateTableAsync(int, CancellationToken)"/>).</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The moment the account's sessions became valid, in UTC; or <see langword="null"/> when no moment ends them.</returns>
        public static async Task<DateTimeOffset?> GetSessionsValidFromAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                SELECT sessions_valid_from
                FROM {Constants.TableName.User}
                WHERE email = @email;";

            // No catch around the statement: an error here is not a value, and answering null with it would tell
            // the caller that no session is ended when nothing was read at all.
            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

            object? result = await npgsqlCommand.ExecuteScalarAsync(cancellationToken);
            if (result is null || result is DBNull)
            {
                return null;
            }

            return new DateTimeOffset((DateTime)result, TimeSpan.Zero);
        }

        /// <summary>
        /// Asynchronously reads when the sessions of an account became valid, by e-mail, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The moment the account's sessions became valid, in UTC; or <see langword="null"/> when no moment ends them, there is no connection, or the account does not exist. A database error propagates.</returns>
        public async Task<DateTimeOffset?> GetSessionsValidFromAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetSessionsValidFromAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }
    }
}
