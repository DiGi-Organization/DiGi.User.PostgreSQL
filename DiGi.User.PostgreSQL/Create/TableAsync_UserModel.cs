using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table of the AI models connected by users (<see cref="Constants.TableName.UserModel"/>) and its indexes when they do not exist, after the users table it references.
        /// <para>A row of a cloud service holds the user's key only in encrypted form; the secret that opens it is on the web server. The check constraint keeps the two kinds apart: a cloud service has a provider and a key and no machine, a model on the user's own computer has a machine and no key. A name is unique within an account without regard to case, and an account has at most one default. Deleting the user deletes the rows. Every statement is idempotent.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the table exists afterwards; false when the connection is null.</returns>
        public static async Task<bool> TableAsync_UserModel(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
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
                CREATE TABLE IF NOT EXISTS {Constants.TableName.UserModel} (
                    id UUID PRIMARY KEY,
                    user_id INTEGER NOT NULL REFERENCES {Constants.TableName.User} (id) ON DELETE CASCADE,
                    kind SMALLINT NOT NULL,
                    name TEXT NOT NULL,
                    provider TEXT,
                    model TEXT NOT NULL,
                    key_encrypted BYTEA,
                    key_nonce BYTEA,
                    key_version SMALLINT,
                    key_hint TEXT,
                    node_id UUID,
                    is_default BOOLEAN NOT NULL DEFAULT false,
                    created_at timestamptz NOT NULL DEFAULT now(),
                    last_used_at timestamptz,
                    tested_at timestamptz,
                    test_result SMALLINT NOT NULL DEFAULT 0,
                    CONSTRAINT {Constants.TableName.UserModel}_kind_check CHECK (
                        (kind = 1 AND provider IS NOT NULL AND key_encrypted IS NOT NULL AND key_nonce IS NOT NULL AND key_version IS NOT NULL AND key_hint IS NOT NULL AND node_id IS NULL)
                        OR (kind = 2 AND key_encrypted IS NULL AND key_nonce IS NULL AND key_version IS NULL AND key_hint IS NULL AND node_id IS NOT NULL)
                    )
                );

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.UserModel_Name}
                ON {Constants.TableName.UserModel} (user_id, lower(name));

                CREATE UNIQUE INDEX IF NOT EXISTS idx_{Constants.TableName.UserModel}_default
                ON {Constants.TableName.UserModel} (user_id) WHERE is_default;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
