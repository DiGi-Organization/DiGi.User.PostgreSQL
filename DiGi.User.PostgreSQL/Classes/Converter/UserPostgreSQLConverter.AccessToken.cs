using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    using UserAccessToken = User.Classes.UserAccessToken;

    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously stores a new personal access token of a user - its description and the SHA-256 hash of its secret - unless the user already holds the maximum number of active tokens.
        /// <para>The count and the insert are one statement, so two concurrent requests cannot both pass the limit. A user that does not exist stores nothing (the email references <c>users</c>).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner.</param>
        /// <param name="userAccessToken">The token description to store.</param>
        /// <param name="tokenHash">The SHA-256 hash of the token secret, as lowercase hex.</param>
        /// <param name="activeTokenCount_Maximum">The most active (not revoked, not expired) tokens the user may hold, this one included.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the token was stored; false when an argument is missing, the user does not exist or already holds the maximum.</returns>
        public static async Task<bool> InsertUserAccessTokenAsync(NpgsqlConnection? npgsqlConnection, string? email, UserAccessToken? userAccessToken, string? tokenHash, int activeTokenCount_Maximum, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || userAccessToken is null || string.IsNullOrWhiteSpace(userAccessToken.Scope) || string.IsNullOrWhiteSpace(tokenHash))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_UserAccessToken(commandTimeout, cancellationToken))
            {
                return false;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.UserAccessToken} (id, email, name, scope, token_hash, created_at, expires_at)
                SELECT @id, u.email, @name, @scope, @token_hash, @created_at, @expires_at
                FROM {Constants.TableName.User} u
                WHERE u.email = @email
                  AND (
                      SELECT count(*)
                      FROM {Constants.TableName.UserAccessToken} t
                      WHERE t.email = @email AND t.revoked_at IS NULL AND t.expires_at > now()
                  ) < @maximum;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = userAccessToken.Id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = (object?)userAccessToken.Name ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("scope", NpgsqlDbType.Text) { Value = userAccessToken.Scope });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_hash", NpgsqlDbType.Text) { Value = tokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_at", NpgsqlDbType.TimestampTz) { Value = userAccessToken.CreatedAt.ToUniversalTime() });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = userAccessToken.ExpiresAt.ToUniversalTime() });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("maximum", NpgsqlDbType.Bigint) { Value = (long)activeTokenCount_Maximum });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0;
        }

        /// <summary>
        /// Asynchronously stores a new personal access token of a user, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="userAccessToken">The token description to store.</param>
        /// <param name="tokenHash">The SHA-256 hash of the token secret, as lowercase hex.</param>
        /// <param name="activeTokenCount_Maximum">The most active tokens the user may hold, this one included.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the token was stored; otherwise, false.</returns>
        public async Task<bool> InsertUserAccessTokenAsync(string? email, UserAccessToken? userAccessToken, string? tokenHash, int activeTokenCount_Maximum, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await InsertUserAccessTokenAsync(npgsqlConnection, email, userAccessToken, tokenHash, activeTokenCount_Maximum, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously lists the active personal access tokens of a user - not revoked, not expired - newest first. The hashes are never read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The token descriptions, an empty list when the user holds none or the table does not exist yet, or null when an argument is missing.</returns>
        public static async Task<List<UserAccessToken>?> GetUserAccessTokensAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                SELECT id, name, scope, created_at, expires_at, revoked_at
                FROM {Constants.TableName.UserAccessToken}
                WHERE email = @email AND revoked_at IS NULL AND expires_at > now()
                ORDER BY created_at DESC;";

            List<UserAccessToken> result = [];
            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new UserAccessToken(
                        npgsqlDataReader.GetGuid(0),
                        npgsqlDataReader.IsDBNull(1) ? null : npgsqlDataReader.GetString(1),
                        npgsqlDataReader.GetString(2),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(3),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(4),
                        npgsqlDataReader.IsDBNull(5) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(5)));
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return result;
        }

        /// <summary>
        /// Asynchronously lists the active personal access tokens of a user, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The token descriptions, or null when nothing could be read.</returns>
        public async Task<List<UserAccessToken>?> GetUserAccessTokensAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetUserAccessTokensAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously revokes one personal access token of a user. The token is matched by its identifier and its owner together, so a user can never revoke another user's token.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the token.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an active token of that user was revoked; false when none matched, it was already revoked, or the table does not exist yet.</returns>
        public static async Task<bool> RevokeUserAccessTokenAsync(NpgsqlConnection? npgsqlConnection, string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.UserAccessToken}
                SET revoked_at = now()
                WHERE id = @id AND email = @email AND revoked_at IS NULL;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }

        /// <summary>
        /// Asynchronously revokes one personal access token of a user, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the token.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when an active token of that user was revoked; otherwise, false.</returns>
        public async Task<bool> RevokeUserAccessTokenAsync(string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await RevokeUserAccessTokenAsync(npgsqlConnection, email, id, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously resolves the hash of a presented personal access token to the email of its owner, for one scope.
        /// <para>Only an active token answers - not revoked, not expired, issued for exactly this scope - and only while its owner still exists. Everything else, a missing table included, answers null.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="tokenHash">The SHA-256 hash of the presented secret, as lowercase hex.</param>
        /// <param name="scope">The scope the calling route requires.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The owner's email, or null.</returns>
        public static async Task<string?> GetUserAccessTokenEmailAsync(NpgsqlConnection? npgsqlConnection, string? tokenHash, string? scope, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(tokenHash) || string.IsNullOrWhiteSpace(scope))
            {
                return null;
            }

            string commandText = $@"
                SELECT t.email
                FROM {Constants.TableName.UserAccessToken} t
                JOIN {Constants.TableName.User} u ON u.email = t.email
                WHERE t.token_hash = @token_hash AND t.scope = @scope AND t.revoked_at IS NULL AND t.expires_at > now()
                LIMIT 1;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_hash", NpgsqlDbType.Text) { Value = tokenHash });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("scope", NpgsqlDbType.Text) { Value = scope });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken) || npgsqlDataReader.IsDBNull(0))
                {
                    return null;
                }

                return npgsqlDataReader.GetString(0);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }

        /// <summary>
        /// Asynchronously resolves the hash of a presented personal access token to the email of its owner, for one scope, automatically managing the connection.
        /// </summary>
        /// <param name="tokenHash">The SHA-256 hash of the presented secret, as lowercase hex.</param>
        /// <param name="scope">The scope the calling route requires.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The owner's email, or null.</returns>
        public async Task<string?> GetUserAccessTokenEmailAsync(string? tokenHash, string? scope, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetUserAccessTokenEmailAsync(npgsqlConnection, tokenHash, scope, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously resolves the hash of a presented personal access token to the email of its owner and the description of the token, for any of the accepted scopes.
        /// <para>Only an active token answers - not revoked, not expired, issued for exactly one of these scopes - and only while its owner still exists. Everything else, a missing table included, answers null.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="tokenHash">The SHA-256 hash of the presented secret, as lowercase hex.</param>
        /// <param name="scopes">The scopes the calling route accepts.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The owner's email and the token description, or null.</returns>
        public static async Task<(string Email, UserAccessToken UserAccessToken)?> GetUserAccessTokenOwnerAsync(NpgsqlConnection? npgsqlConnection, string? tokenHash, IReadOnlyCollection<string>? scopes, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(tokenHash) || scopes is null || scopes.Count == 0)
            {
                return null;
            }

            string commandText = $@"
                SELECT t.email, t.id, t.name, t.scope, t.created_at, t.expires_at, t.revoked_at
                FROM {Constants.TableName.UserAccessToken} t
                JOIN {Constants.TableName.User} u ON u.email = t.email
                WHERE t.token_hash = @token_hash AND t.scope = ANY(@scopes) AND t.revoked_at IS NULL AND t.expires_at > now()
                LIMIT 1;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_hash", NpgsqlDbType.Text) { Value = tokenHash });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("scopes", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = scopes.ToArray() });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken) || npgsqlDataReader.IsDBNull(0))
                {
                    return null;
                }

                UserAccessToken userAccessToken = new(
                    npgsqlDataReader.GetGuid(1),
                    npgsqlDataReader.IsDBNull(2) ? null : npgsqlDataReader.GetString(2),
                    npgsqlDataReader.GetString(3),
                    npgsqlDataReader.GetFieldValue<DateTimeOffset>(4),
                    npgsqlDataReader.GetFieldValue<DateTimeOffset>(5),
                    npgsqlDataReader.IsDBNull(6) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(6));

                return (npgsqlDataReader.GetString(0), userAccessToken);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }

        /// <summary>
        /// Asynchronously resolves the hash of a presented personal access token to the email of its owner and the description of the token, for any of the accepted scopes, automatically managing the connection.
        /// </summary>
        /// <param name="tokenHash">The SHA-256 hash of the presented secret, as lowercase hex.</param>
        /// <param name="scopes">The scopes the calling route accepts.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The owner's email and the token description, or null.</returns>
        public async Task<(string Email, UserAccessToken UserAccessToken)?> GetUserAccessTokenOwnerAsync(string? tokenHash, IReadOnlyCollection<string>? scopes, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetUserAccessTokenOwnerAsync(npgsqlConnection, tokenHash, scopes, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the active personal access tokens of the given scopes with the accounts that own them: not revoked and not expired.
        /// The hash of a token is never read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="scopes">The scopes.</param>
        /// <param name="userId">The account, or null for every account.</param>
        /// <param name="commandTimeout">The command timeout in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The tokens, newest first; empty when there is none; null without a connection or a scope.</returns>
        public static async Task<List<(int UserId, string Email, UserAccessToken UserAccessToken)>?> GetUserAccessTokensByScopesAsync(NpgsqlConnection? npgsqlConnection, IReadOnlyCollection<string>? scopes, int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || scopes is null || scopes.Count == 0)
            {
                return null;
            }

            string commandText = $@"
                SELECT u.id, t.email, t.id, t.name, t.scope, t.created_at, t.expires_at, t.revoked_at
                FROM {Constants.TableName.UserAccessToken} t
                JOIN {Constants.TableName.User} u ON u.email = t.email
                WHERE t.scope = ANY(@scopes) AND t.revoked_at IS NULL AND t.expires_at > now()
                    {(userId is null ? string.Empty : "AND u.id = @user_id")}
                ORDER BY t.created_at DESC, t.id;";

            List<(int UserId, string Email, UserAccessToken UserAccessToken)> result = [];
            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("scopes", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = scopes.ToArray() });
                if (userId is not null)
                {
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId.Value });
                }

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add((npgsqlDataReader.GetInt32(0), npgsqlDataReader.GetString(1), new UserAccessToken(
                        npgsqlDataReader.GetGuid(2),
                        npgsqlDataReader.IsDBNull(3) ? null : npgsqlDataReader.GetString(3),
                        npgsqlDataReader.GetString(4),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(5),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(6),
                        npgsqlDataReader.IsDBNull(7) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(7))));
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return result;
        }

        /// <summary>
        /// Gets the active personal access tokens of the given scopes with the accounts that own them, over a connection of its own.
        /// </summary>
        /// <param name="scopes">The scopes.</param>
        /// <param name="userId">The account, or null for every account.</param>
        /// <param name="commandTimeout">The command timeout in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The tokens, newest first; empty when there is none; null without a connection or a scope.</returns>
        public async Task<List<(int UserId, string Email, UserAccessToken UserAccessToken)>?> GetUserAccessTokensByScopesAsync(IReadOnlyCollection<string>? scopes, int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetUserAccessTokensByScopesAsync(npgsqlConnection, scopes, userId, commandTimeout, cancellationToken);
        }
    }
}
