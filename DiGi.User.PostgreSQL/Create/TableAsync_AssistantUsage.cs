using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the assistant usage table (<see cref="Constants.TableName.AssistantUsage"/>) when it does not exist, after the users table it references.
        /// <para>One row is one account's assistant usage of one kind of model on one day, in UTC: own models and the operator's models are counted in separate rows (<c>own_model</c>), so a limit on one kind is not spent by the other. The primary key <c>(user_id, day, own_model)</c> makes the daily add an insert-or-add against a known row, so two adds at the same moment are both counted. Deleting the user deletes the rows. Rows older than <see cref="Constants.AssistantUsage.RetentionDays"/> days are removed by the add path; the column set is the one the documentation fixes (D116). Every statement is idempotent.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the table exists afterwards; false when the connection is null.</returns>
        public static async Task<bool> TableAsync_AssistantUsage(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_User(commandTimeout, cancellationToken))
            {
                return false;
            }

            // messages and tokens are NOT NULL without being asked to be: the totals of a day are sums, and a
            // NULL would poison every later add of that row instead of counting as zero.
            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.AssistantUsage} (
                    user_id INTEGER NOT NULL REFERENCES {Constants.TableName.User} (id) ON DELETE CASCADE,
                    day date NOT NULL,
                    own_model BOOLEAN NOT NULL,
                    messages INTEGER NOT NULL,
                    tokens BIGINT NOT NULL,
                    PRIMARY KEY (user_id, day, own_model)
                );";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
