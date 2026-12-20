using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the assistant setting table (<see cref="Constants.TableName.AssistantSetting"/>) when it does not exist, after the users table it references.
        /// <para>One row is one value of one assistant setting key at one level, with the same columns as the settings table of DiGi.Node: <c>source</c> (<see cref="DiGi.User.Enums.AssistantSettingSource"/>) says who the value is for, <c>user_id</c> is the account (NULL only for the value for everybody), <c>value</c> and <c>previous_value</c> hold the new and the value before this change, <c>effective_at</c> is when the change starts (now, for the assistant limits), and <c>reason</c> is the operator's note. Deleting the user deletes its rows.</para>
        /// <para>The unique key is <c>UNIQUE NULLS NOT DISTINCT (key, source, user_id)</c>, so one level holds at most one value per key and the value for everybody (user_id NULL) matches itself on an insert-or-add. No row means no value at that level; a reset deletes the row.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the table exists afterwards; false when the connection is null.</returns>
        public static async Task<bool> TableAsync_AssistantSetting(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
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
                CREATE TABLE IF NOT EXISTS {Constants.TableName.AssistantSetting} (
                    key TEXT NOT NULL,
                    source SMALLINT NOT NULL,
                    user_id INTEGER REFERENCES {Constants.TableName.User} (id) ON DELETE CASCADE,
                    value BIGINT,
                    previous_value BIGINT,
                    effective_at timestamptz NOT NULL,
                    reason TEXT,
                    updated_at timestamptz NOT NULL,
                    UNIQUE NULLS NOT DISTINCT (key, source, user_id)
                );";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
