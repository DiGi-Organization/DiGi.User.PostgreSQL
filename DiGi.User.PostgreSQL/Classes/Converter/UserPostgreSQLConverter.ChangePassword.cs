using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

// The simple name `UserCredential` would otherwise have to be spelled through the `DiGi.User` namespace from
// inside `DiGi.User.PostgreSQL.Classes`, as the converter's own file does with its aliases.
using UserCredential = DiGi.User.Classes.UserCredential;

namespace DiGi.User.PostgreSQL.Classes
{
    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Stores a new password for an existing account and, in the same transaction, moves
        /// <c>sessions_valid_from</c> to this moment and ends the account's personal access tokens - the three things
        /// setting a password does (21 §5 point 6). Built on <see cref="SetUserCredentialAsync(NpgsqlConnection?, UserCredential?, int, CancellationToken)"/>:
        /// the same validation, the same create-then-act opening and the same three credential columns, extended with
        /// the moment and the tokens so that one commit carries all of it.
        /// <para>The three are one transaction: if any part fails, nothing of it is left behind - the password, the
        /// moment and the tokens stay exactly as they were, and the failure is logged and rethrown so the caller can
        /// say what did not happen. A caller that rolls back because the account does not exist answers false without
        /// an exception, as the write it is built on does.</para>
        /// <para>Ending the tokens is the default; the caller keeps them only by asking for it (21 §5 point 6). The
        /// tokens are the rows of <c>user_access_tokens</c> of this account, marked revoked - the same mark a single
        /// revoke by id puts on one of them.</para>
        /// <para>The value is written to the row, never kept in memory, so a session issued before this moment is
        /// refused after a restart as well as during a run.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userCredential">The new credential of an existing account; its email names the account.</param>
        /// <param name="endAccessTokens">True to end the account's personal access tokens with the password; false to keep them.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the password was stored; false when an input or the account is missing - in which case nothing was changed.</returns>
        public static async Task<bool> ChangePasswordAsync(NpgsqlConnection? npgsqlConnection, UserCredential? userCredential, bool endAccessTokens, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || userCredential is null || string.IsNullOrWhiteSpace(userCredential.Email) || string.IsNullOrWhiteSpace(userCredential.PasswordHash) || string.IsNullOrWhiteSpace(userCredential.PasswordSalt) || userCredential.PasswordIterations <= 0)
            {
                return false;
            }

            if (!await CreateTableAsync(npgsqlConnection, commandTimeout, cancellationToken))
            {
                return false;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            try
            {
                // The credential columns of SetUserCredentialAsync, with the moment added: one statement covers the
                // two halves that belong to the same row, so they cannot land one without the other.
                string commandText = $@"
                    UPDATE {Constants.TableName.User}
                    SET password_hash = @passwordHash,
                        password_salt = @passwordSalt,
                        password_iterations = @passwordIterations,
                        sessions_valid_from = now(),
                        updated_at = now()
                    WHERE email = @email;";

                await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("passwordHash", NpgsqlDbType.Text) { Value = userCredential.PasswordHash });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("passwordSalt", NpgsqlDbType.Text) { Value = userCredential.PasswordSalt });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("passwordIterations", NpgsqlDbType.Integer) { Value = userCredential.PasswordIterations });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = userCredential.Email });

                    if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 0)
                    {
                        // No such account: the transaction is left uncommitted and is rolled back when it goes out
                        // of scope, so the tokens of nobody are touched either.
                        return false;
                    }
                }

                if (endAccessTokens)
                {
                    string commandText_Tokens = $@"
                        UPDATE {Constants.TableName.UserAccessToken}
                        SET revoked_at = now()
                        WHERE email = @email AND revoked_at IS NULL;";

                    await using NpgsqlCommand npgsqlCommand_Tokens = new(commandText_Tokens, npgsqlConnection, npgsqlTransaction);
                    npgsqlCommand_Tokens.CommandTimeout = commandTimeout;
                    npgsqlCommand_Tokens.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = userCredential.Email });
                    await npgsqlCommand_Tokens.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlTransaction.CommitAsync(cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Disposed uncommitted, which rolls back: nothing of the password, the moment or the tokens is left.
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "The password of {Email} was not changed - the password, sessions_valid_from and the access tokens are unchanged", userCredential.Email);
                throw;
            }

            Serilog.Modify.Log("The password of {Email} was changed; sessions valid from now; access tokens {Tokens}", userCredential.Email, endAccessTokens ? "ended" : "kept");
            return true;
        }

        /// <summary>
        /// Stores a new password for an existing account, automatically managing the connection, and in the same
        /// transaction moves <c>sessions_valid_from</c> and ends the account's personal access tokens unless they are
        /// asked to be kept. See <see cref="ChangePasswordAsync(NpgsqlConnection?, UserCredential?, bool, int, CancellationToken)"/>
        /// for what the three do together and what a failure leaves behind.
        /// </summary>
        /// <param name="userCredential">The new credential of an existing account; its email names the account.</param>
        /// <param name="endAccessTokens">True to end the account's personal access tokens with the password; false to keep them.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the password was stored; false when an input or the account is missing, or there is no connection - in which case nothing was changed.</returns>
        public async Task<bool> ChangePasswordAsync(UserCredential? userCredential, bool endAccessTokens, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await ChangePasswordAsync(npgsqlConnection, userCredential, endAccessTokens, commandTimeout, cancellationToken);
        }
    }
}
