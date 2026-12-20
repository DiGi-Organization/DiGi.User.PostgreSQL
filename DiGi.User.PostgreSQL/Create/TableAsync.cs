using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL
{
    /// <summary>
    /// Provides static extension methods on <see cref="NpgsqlConnection"/> for the data-definition operations of the User schema.
    /// </summary>
    public static partial class Create
    {
        /// <summary>
        /// Asynchronously creates the users table in the PostgreSQL database if it does not already exist, and brings an
        /// existing table up to the current column set.
        /// <para>Every statement is idempotent (<c>IF NOT EXISTS</c>), so the method is safe to run on every
        /// write and read path, mirroring the create-then-act pattern used by the converter.</para>
        /// <para>The <c>ALTER TABLE ... ADD COLUMN IF NOT EXISTS</c> statements are the migration for databases whose users
        /// table predates the credential and level columns: <c>CREATE TABLE IF NOT EXISTS</c> alone does nothing to a table
        /// that already exists. A database is migrated only by a path that calls this method, which the converter's write
        /// operations do; a read against an unmigrated database fails with <c>42703 column does not exist</c>.</para>
        /// <para><c>assistant_access</c> (<see cref="DiGi.User.Enums.AssistantAccess"/>) starts unset (<see cref="DiGi.User.Enums.AssistantAccess.Undefined"/>) for every account and counts as Off; a value is stored when the operator chooses one in the GIS tray, so the tray can name the accounts still without a value (23 §8). Only when the column is added to an existing table do its owner-level accounts start with every model, so an owner who switches it off later stays off.</para>
        /// <para><c>shared_data_writer</c> (<c>boolean NOT NULL DEFAULT false</c>) is off for every account. Only when the column
        /// is added to an existing table do its owner-level accounts start on, so an owner the operator switches off later stays off.</para>
        /// <para><c>sessions_valid_from</c> (<c>timestamptz NULL</c>) is the single point that ends sessions: a token issued before
        /// it is refused. It starts as NULL for every account, existing ones included, and NULL means no session is ended - so a
        /// database that gains the column keeps the sessions it already has. It is moved to the moment of a password change by
        /// <see cref="Classes.UserPostgreSQLConverter.ChangePasswordAsync(Npgsql.NpgsqlConnection?, DiGi.User.Classes.UserCredential?, bool, int, System.Threading.CancellationToken)"/>,
        /// which is what makes an older session refused after a restart: the value is read from the row, never from memory.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The <see cref="NpgsqlConnection"/> instance used to execute the command.</param>
        /// <param name="commandTimeout">The timeout in seconds for the execution of the command.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to monitor for cancellation requests.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is true if the table was created or brought up to the current column set; false only when the connection is null. A statement-level failure - permissions, an object that collides with the DDL - propagates as an <see cref="NpgsqlException"/> rather than returning false, so the caller reports what actually failed instead of a bare false that names nothing.</returns>
        public static async Task<bool> TableAsync_User(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            // The email column is the natural key: it is NOT NULL and UNIQUE, so an
            // INSERT ... ON CONFLICT (email) upsert is deterministic and needs no NULLS NOT DISTINCT.
            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.User} (
                    id SERIAL PRIMARY KEY,
                    email TEXT NOT NULL UNIQUE,
                    first_name TEXT,
                    last_name TEXT,
                    level INTEGER DEFAULT 0,
                    password_hash TEXT,
                    password_salt TEXT,
                    password_iterations INTEGER,
                    assistant_access SMALLINT NOT NULL DEFAULT {(int)User.Enums.AssistantAccess.Undefined},
                    shared_data_writer BOOLEAN NOT NULL DEFAULT false,
                    sessions_valid_from timestamptz,
                    object JSONB,
                    created_at timestamptz DEFAULT now(),
                    updated_at timestamptz DEFAULT now()
                );

                -- Migration for tables created before these columns existed. CREATE TABLE IF NOT EXISTS above is a
                -- no-op once the table exists, so a pre-existing users table gains them only here.
                ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS level INTEGER DEFAULT 0;
                ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS password_hash TEXT;
                ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS password_salt TEXT;
                ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS password_iterations INTEGER;
                -- Nullable and deliberately backfilled with nothing: an existing account that gains the column
                -- keeps every session it has, because NULL means no session is ended.
                ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS sessions_valid_from timestamptz;

                -- Once only, when the column is added: the owner keeps every model.
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid = '{Constants.TableName.User}'::regclass AND attname = 'assistant_access' AND NOT attisdropped) THEN
                        ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS assistant_access SMALLINT NOT NULL DEFAULT {(int)User.Enums.AssistantAccess.Undefined};
                        UPDATE {Constants.TableName.User} SET assistant_access = {(int)User.Enums.AssistantAccess.AllModels} WHERE level >= {(int)User.Enums.UserLevel.Owner};
                    END IF;
                END $$;

                -- Every account nobody has chosen a value for yet stays unset. The statement is idempotent and
                -- also repairs the default of a database whose column predates it: a column that defaults to Off
                -- marks every new account as chosen, and no account would ever show as still without a value.
                ALTER TABLE {Constants.TableName.User} ALTER COLUMN assistant_access SET DEFAULT {(int)User.Enums.AssistantAccess.Undefined};

                -- Once only, when the column is added: the owner's accounts may write shared data.
                DO $$
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM pg_attribute WHERE attrelid = '{Constants.TableName.User}'::regclass AND attname = 'shared_data_writer' AND NOT attisdropped) THEN
                        ALTER TABLE {Constants.TableName.User} ADD COLUMN IF NOT EXISTS shared_data_writer BOOLEAN NOT NULL DEFAULT false;
                        UPDATE {Constants.TableName.User} SET shared_data_writer = true WHERE level >= {(int)User.Enums.UserLevel.Owner};
                    END IF;
                END $$;

                -- email already carries a UNIQUE index from the constraint, so it needs no second one.
                CREATE INDEX IF NOT EXISTS idx_{Constants.TableName.User}_last_name
                ON {Constants.TableName.User} (last_name);";

            // No catch around the statement: a failure here is the reason the table is missing, and swallowing
            // it used to turn a permission or DDL error into a bare false that named nothing. It propagates to
            // the task that asked for the table, which carries it as its exception and shows it to the operator.
            // Explicitly using NpgsqlCommand type instead of implicit typing
            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
