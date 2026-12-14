using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the personal access token table (<see cref="Constants.TableName.UserAccessToken"/>) and its indexes when they do not exist, after the users table it references.
        /// <para>A row holds the SHA-256 hash of a token, never the secret: the hash is unique, so a presented token is resolved by one index lookup. The owner's email references <c>users(email)</c> with <c>ON DELETE CASCADE</c>, so deleting a user deletes every token of theirs, and a token can never outlive the account it acts for. Every statement is idempotent.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the table exists afterwards; false when the connection is null.</returns>
        public static async Task<bool> TableAsync_UserAccessToken(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_User(commandTimeout, cancellationToken))
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.UserAccessToken} (
                    id UUID PRIMARY KEY,
                    email TEXT NOT NULL REFERENCES {Constants.TableName.User} (email) ON DELETE CASCADE,
                    name TEXT,
                    scope TEXT NOT NULL,
                    token_hash TEXT NOT NULL UNIQUE,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    expires_at timestamptz NOT NULL,
                    revoked_at timestamptz
                );

                CREATE INDEX IF NOT EXISTS idx_{Constants.TableName.UserAccessToken}_email
                ON {Constants.TableName.UserAccessToken} (email);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
