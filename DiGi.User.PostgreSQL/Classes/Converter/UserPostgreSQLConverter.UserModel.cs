using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    using UserModel = User.Classes.UserModel;
    using UserModelChange = User.Enums.UserModelChange;
    using UserModelKey = User.Classes.UserModelKey;
    using UserModelKind = User.Enums.UserModelKind;
    using UserModelTestResult = User.Enums.UserModelTestResult;

    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously lists the AI models a user connected, in the order they were added. The encrypted keys are never read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The connections, an empty list when there are none or the table does not exist yet, or null when an argument is missing.</returns>
        public static async Task<List<UserModel>?> GetUserModelsAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                SELECT m.id, m.kind, m.name, m.provider, m.model, m.key_hint, m.node_id, m.is_default, m.created_at, m.last_used_at, m.tested_at, m.test_result
                FROM {Constants.TableName.UserModel} m
                JOIN {Constants.TableName.User} u ON u.id = m.user_id
                WHERE u.email = @email
                ORDER BY m.created_at, m.id;";

            List<UserModel> result = [];
            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new UserModel(
                        npgsqlDataReader.GetGuid(0),
                        (UserModelKind)npgsqlDataReader.GetInt16(1),
                        npgsqlDataReader.GetString(2),
                        npgsqlDataReader.IsDBNull(3) ? null : npgsqlDataReader.GetString(3),
                        npgsqlDataReader.GetString(4),
                        npgsqlDataReader.IsDBNull(5) ? null : npgsqlDataReader.GetString(5),
                        npgsqlDataReader.IsDBNull(6) ? null : npgsqlDataReader.GetGuid(6),
                        npgsqlDataReader.GetBoolean(7),
                        npgsqlDataReader.GetFieldValue<DateTimeOffset>(8),
                        npgsqlDataReader.IsDBNull(9) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(9),
                        npgsqlDataReader.IsDBNull(10) ? null : npgsqlDataReader.GetFieldValue<DateTimeOffset>(10),
                        (UserModelTestResult)npgsqlDataReader.GetInt16(11)));
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return result;
        }

        /// <summary>
        /// Asynchronously lists the AI models a user connected, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The connections, or null when nothing could be read.</returns>
        public async Task<List<UserModel>?> GetUserModelsAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetUserModelsAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously adds an AI model to an account, never as its default and as not tested, unless the account already has the maximum number.
        /// <para>The user row is locked for the count and the insert, so two concurrent requests cannot both pass the limit. The connection must not have an open transaction.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner.</param>
        /// <param name="userModel">The connection: for a cloud service with a provider, a key hint and <paramref name="userModelKey"/>; for the user's own computer with a machine and without a key.</param>
        /// <param name="userModelKey">The encrypted key, or null for the user's own computer.</param>
        /// <param name="count_Maximum">The most connections the account may have, this one included.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was stored.</returns>
        public static async Task<UserModelChange> InsertUserModelAsync(NpgsqlConnection? npgsqlConnection, string? email, UserModel? userModel, UserModelKey? userModelKey, int count_Maximum, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || userModel is null || userModel.Id == Guid.Empty || string.IsNullOrWhiteSpace(userModel.Name) || string.IsNullOrWhiteSpace(userModel.Model))
            {
                return UserModelChange.Undefined;
            }

            if (!await npgsqlConnection.TableAsync_UserModel(commandTimeout, cancellationToken))
            {
                return UserModelChange.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            if (await LockUserAsync(npgsqlConnection, npgsqlTransaction, email, commandTimeout, cancellationToken) is not int userId)
            {
                return UserModelChange.NotFound;
            }

            await using (NpgsqlCommand npgsqlCommand_Count = new($"SELECT count(*) FROM {Constants.TableName.UserModel} WHERE user_id = @user_id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand_Count.CommandTimeout = commandTimeout;
                npgsqlCommand_Count.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                if (await npgsqlCommand_Count.ExecuteScalarAsync(cancellationToken) is long count && count >= count_Maximum)
                {
                    return UserModelChange.LimitReached;
                }
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.UserModel} (id, user_id, kind, name, provider, model, key_encrypted, key_nonce, key_version, key_hint, node_id, created_at)
                VALUES (@id, @user_id, @kind, @name, @provider, @model, @key_encrypted, @key_nonce, @key_version, @key_hint, @node_id, @created_at);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = userModel.Id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("kind", NpgsqlDbType.Smallint) { Value = (short)userModel.Kind });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = userModel.Name });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("provider", NpgsqlDbType.Text) { Value = (object?)userModel.Provider ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("model", NpgsqlDbType.Text) { Value = userModel.Model });
            AddKeyParameters(npgsqlCommand, userModelKey, userModelKey is null ? null : userModel.KeyHint);
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)userModel.NodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_at", NpgsqlDbType.TimestampTz) { Value = userModel.CreatedAt.ToUniversalTime() });

            try
            {
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return postgresException.ConstraintName == Constants.IndexName.UserModel_Name ? UserModelChange.NameTaken : UserModelChange.IdentifierTaken;
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return UserModelChange.Done;
        }

        /// <summary>
        /// Asynchronously adds an AI model to an account, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="userModel">The connection.</param>
        /// <param name="userModelKey">The encrypted key, or null for the user's own computer.</param>
        /// <param name="count_Maximum">The most connections the account may have, this one included.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was stored.</returns>
        public async Task<UserModelChange> InsertUserModelAsync(string? email, UserModel? userModel, UserModelKey? userModelKey, int count_Maximum, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return UserModelChange.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await InsertUserModelAsync(npgsqlConnection, email, userModel, userModelKey, count_Maximum, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously changes the name and the model of a connection and, when one is given, replaces its key. A changed model or key clears the last test result.
        /// <para>The kind, the service and the machine of a connection never change: the encrypted key is bound to the service. A key is accepted for a cloud service only; for the user's own computer it answers <see cref="UserModelChange.NotFound"/>.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="name">The new name.</param>
        /// <param name="model">The new model.</param>
        /// <param name="userModelKey">The new encrypted key, or null to keep the stored one.</param>
        /// <param name="keyHint">The last characters of the new key; ignored without <paramref name="userModelKey"/>.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was changed.</returns>
        public static async Task<UserModelChange> UpdateUserModelAsync(
            NpgsqlConnection? npgsqlConnection,
            string? email,
            Guid id,
            string? name,
            string? model,
            UserModelKey? userModelKey,
            string? keyHint,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(model))
            {
                return UserModelChange.Undefined;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.UserModel} m
                SET name = @name,
                    model = @model,
                    key_encrypted = CASE WHEN @has_key THEN @key_encrypted ELSE m.key_encrypted END,
                    key_nonce = CASE WHEN @has_key THEN @key_nonce ELSE m.key_nonce END,
                    key_version = CASE WHEN @has_key THEN @key_version ELSE m.key_version END,
                    key_hint = CASE WHEN @has_key THEN @key_hint ELSE m.key_hint END,
                    tested_at = CASE WHEN @has_key OR m.model <> @model THEN NULL ELSE m.tested_at END,
                    test_result = CASE WHEN @has_key OR m.model <> @model THEN 0 ELSE m.test_result END
                FROM {Constants.TableName.User} u
                WHERE m.id = @id AND u.id = m.user_id AND u.email = @email AND (NOT @has_key OR m.kind = {(int)UserModelKind.Cloud});";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = name });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("model", NpgsqlDbType.Text) { Value = model });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("has_key", NpgsqlDbType.Boolean) { Value = userModelKey is not null });
                AddKeyParameters(npgsqlCommand, userModelKey, keyHint);

                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0 ? UserModelChange.Done : UserModelChange.NotFound;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return UserModelChange.NameTaken;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return UserModelChange.NotFound;
            }
        }

        /// <summary>
        /// Asynchronously changes the name, the model and, when one is given, the key of a connection, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="name">The new name.</param>
        /// <param name="model">The new model.</param>
        /// <param name="userModelKey">The new encrypted key, or null to keep the stored one.</param>
        /// <param name="keyHint">The last characters of the new key; ignored without <paramref name="userModelKey"/>.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was changed.</returns>
        public async Task<UserModelChange> UpdateUserModelAsync(
            string? email,
            Guid id,
            string? name,
            string? model,
            UserModelKey? userModelKey,
            string? keyHint,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return UserModelChange.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await UpdateUserModelAsync(npgsqlConnection, email, id, name, model, userModelKey, keyHint, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously makes a connection the default of its account in place of any other, or takes the default away from it, so that new chats start with DiGi's model again.
        /// <para>The connection must not have an open transaction.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="isDefault">True to make it the default; false to take the default away.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>True when the connection exists; otherwise, false, and the default is unchanged.</returns>
        public static async Task<bool> SetUserModelDefaultAsync(NpgsqlConnection? npgsqlConnection, string? email, Guid id, bool isDefault, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            try
            {
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

                // Locked, so that two concurrent changes cannot both set a default and break the unique index.
                if (await LockUserAsync(npgsqlConnection, npgsqlTransaction, email, commandTimeout, cancellationToken) is not int userId)
                {
                    return false;
                }

                // Two statements: the unique index is checked row by row, so one statement could meet two defaults.
                if (isDefault)
                {
                    await using NpgsqlCommand npgsqlCommand_Clear = new($"UPDATE {Constants.TableName.UserModel} SET is_default = false WHERE user_id = @user_id AND is_default AND id <> @id;", npgsqlConnection, npgsqlTransaction);
                    npgsqlCommand_Clear.CommandTimeout = commandTimeout;
                    npgsqlCommand_Clear.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                    npgsqlCommand_Clear.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                    await npgsqlCommand_Clear.ExecuteNonQueryAsync(cancellationToken);
                }

                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.UserModel} SET is_default = @is_default WHERE user_id = @user_id AND id = @id;", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("is_default", NpgsqlDbType.Boolean) { Value = isDefault });

                // Nothing matched: leaving without a commit also restores the default cleared above.
                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 0)
                {
                    return false;
                }

                await npgsqlTransaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }

        /// <summary>
        /// Asynchronously makes a connection the default of its account, or takes the default away from it, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="isDefault">True to make it the default; false to take the default away.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns>True when the connection exists; otherwise, false.</returns>
        public async Task<bool> SetUserModelDefaultAsync(string? email, Guid id, bool isDefault, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetUserModelDefaultAsync(npgsqlConnection, email, id, isDefault, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously stores the outcome of a test of a connection, with the time of the database.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelTestResult">The outcome.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the outcome was stored; otherwise, false.</returns>
        public static async Task<bool> SetUserModelTestResultAsync(NpgsqlConnection? npgsqlConnection, string? email, Guid id, UserModelTestResult userModelTestResult, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.UserModel} m
                SET tested_at = now(),
                    test_result = @test_result
                FROM {Constants.TableName.User} u
                WHERE m.id = @id AND u.id = m.user_id AND u.email = @email;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("test_result", NpgsqlDbType.Smallint) { Value = (short)userModelTestResult });

                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }

        /// <summary>
        /// Asynchronously stores the outcome of a test of a connection, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelTestResult">The outcome.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when the outcome was stored; otherwise, false.</returns>
        public async Task<bool> SetUserModelTestResultAsync(string? email, Guid id, UserModelTestResult userModelTestResult, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetUserModelTestResultAsync(npgsqlConnection, email, id, userModelTestResult, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously writes the status of one connection of an account in one statement: the outcome of its last test, the time it was last used and, when one is given, its key re-encrypted with a newer secret. Nothing else changes - not its name, its service, its model, whether it is the default of the account nor when it was added - and, unlike <c>UpdateUserModelAsync</c>, a new key leaves the stored test result and its time as they were.
        /// <para>A key is written for a cloud connection only and only when its version is strictly higher than the stored one; a version that is not higher refuses the whole call with <see cref="UserModelChange.KeyVersionNotHigher"/> and changes not one column of it.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelTestResult">The outcome of a test, or null to keep the stored one; its time of testing is the time of the database.</param>
        /// <param name="used">The time of the last use, or null to keep the stored one.</param>
        /// <param name="userModelKey">The key encrypted with a newer secret, or null to keep the stored one.</param>
        /// <param name="keyHint">The last characters of the new key; ignored without <paramref name="userModelKey"/>.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was changed.</returns>
        public static async Task<UserModelChange> SetUserModelStatusAsync(
            NpgsqlConnection? npgsqlConnection,
            string? email,
            Guid id,
            UserModelTestResult? userModelTestResult,
            DateTimeOffset? used,
            UserModelKey? userModelKey,
            string? keyHint,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email) || id == Guid.Empty)
            {
                return UserModelChange.Undefined;
            }

            if (userModelTestResult.HasValue && (userModelTestResult.Value is UserModelTestResult.Undefined || !Enum.IsDefined(userModelTestResult.Value)))
            {
                return UserModelChange.Undefined;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.UserModel} m
                SET test_result = CASE WHEN @has_result THEN @test_result ELSE m.test_result END,
                    tested_at = CASE WHEN @has_result THEN now() ELSE m.tested_at END,
                    last_used_at = CASE WHEN @has_used THEN @used ELSE m.last_used_at END,
                    key_encrypted = CASE WHEN @has_key THEN @key_encrypted ELSE m.key_encrypted END,
                    key_nonce = CASE WHEN @has_key THEN @key_nonce ELSE m.key_nonce END,
                    key_version = CASE WHEN @has_key THEN @key_version ELSE m.key_version END,
                    key_hint = CASE WHEN @has_key THEN @key_hint ELSE m.key_hint END
                FROM {Constants.TableName.User} u
                WHERE m.id = @id AND u.id = m.user_id AND u.email = @email AND (NOT @has_key OR (m.kind = {(int)UserModelKind.Cloud} AND @key_version > m.key_version));";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("has_result", NpgsqlDbType.Boolean) { Value = userModelTestResult.HasValue });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("test_result", NpgsqlDbType.Smallint) { Value = userModelTestResult.HasValue ? (object)(short)userModelTestResult.Value : DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("has_used", NpgsqlDbType.Boolean) { Value = used.HasValue });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("used", NpgsqlDbType.TimestampTz) { Value = used.HasValue ? (object)used.Value.ToUniversalTime() : DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("has_key", NpgsqlDbType.Boolean) { Value = userModelKey is not null });
                AddKeyParameters(npgsqlCommand, userModelKey, keyHint);

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) > 0)
                {
                    return UserModelChange.Done;
                }

                // Nothing matched: the connection is not there at all, or the key was not encrypted with a newer secret than the stored one.
                await using NpgsqlCommand npgsqlCommand_Exists = new($"SELECT EXISTS(SELECT 1 FROM {Constants.TableName.UserModel} m JOIN {Constants.TableName.User} u ON u.id = m.user_id WHERE m.id = @id AND u.email = @email);", npgsqlConnection);
                npgsqlCommand_Exists.CommandTimeout = commandTimeout;
                npgsqlCommand_Exists.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand_Exists.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                return await npgsqlCommand_Exists.ExecuteScalarAsync(cancellationToken) is true ? UserModelChange.KeyVersionNotHigher : UserModelChange.NotFound;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return UserModelChange.NotFound;
            }
        }

        /// <summary>
        /// Asynchronously writes the status of one connection of an account, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="userModelTestResult">The outcome of a test, or null to keep the stored one.</param>
        /// <param name="used">The time of the last use, or null to keep the stored one.</param>
        /// <param name="userModelKey">The key encrypted with a newer secret, or null to keep the stored one.</param>
        /// <param name="keyHint">The last characters of the new key; ignored without <paramref name="userModelKey"/>.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="UserModelChange.Done"/>, or why nothing was changed.</returns>
        public async Task<UserModelChange> SetUserModelStatusAsync(
            string? email,
            Guid id,
            UserModelTestResult? userModelTestResult,
            DateTimeOffset? used,
            UserModelKey? userModelKey,
            string? keyHint,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return UserModelChange.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetUserModelStatusAsync(npgsqlConnection, email, id, userModelTestResult, used, userModelKey, keyHint, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously reads the encrypted key of a cloud connection for one use and notes the time of that use.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The encrypted key, or null when the account has no such connection or it has no key.</returns>
        public static async Task<UserModelKey?> UseUserModelKeyAsync(NpgsqlConnection? npgsqlConnection, string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.UserModel} m
                SET last_used_at = now()
                FROM {Constants.TableName.User} u
                WHERE m.id = @id AND u.id = m.user_id AND u.email = @email AND m.key_encrypted IS NOT NULL
                RETURNING m.key_encrypted, m.key_nonce, m.key_version;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                return new UserModelKey(System.Convert.ToBase64String(npgsqlDataReader.GetFieldValue<byte[]>(0)), System.Convert.ToBase64String(npgsqlDataReader.GetFieldValue<byte[]>(1)), npgsqlDataReader.GetInt16(2));
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }

        /// <summary>
        /// Asynchronously reads the encrypted key of a cloud connection for one use and notes the time of that use, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>The encrypted key, or null.</returns>
        public async Task<UserModelKey?> UseUserModelKeyAsync(string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await UseUserModelKeyAsync(npgsqlConnection, email, id, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously deletes a connection of an account with its encrypted key.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the owner; a connection of another account is never matched.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when a connection was deleted; otherwise, false.</returns>
        public static async Task<bool> DeleteUserModelAsync(NpgsqlConnection? npgsqlConnection, string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return false;
            }

            string commandText = $@"
                DELETE FROM {Constants.TableName.UserModel} m
                USING {Constants.TableName.User} u
                WHERE m.id = @id AND u.id = m.user_id AND u.email = @email;";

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
        /// Asynchronously deletes a connection of an account with its encrypted key, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the owner.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>True when a connection was deleted; otherwise, false.</returns>
        public async Task<bool> DeleteUserModelAsync(string? email, Guid id, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DeleteUserModelAsync(npgsqlConnection, email, id, commandTimeout, cancellationToken);
        }

        private static void AddKeyParameters(NpgsqlCommand npgsqlCommand, UserModelKey? userModelKey, string? keyHint)
        {
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_encrypted", NpgsqlDbType.Bytea) { Value = userModelKey?.Encrypted is string encrypted ? System.Convert.FromBase64String(encrypted) : DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_nonce", NpgsqlDbType.Bytea) { Value = userModelKey?.Nonce is string nonce ? System.Convert.FromBase64String(nonce) : DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_version", NpgsqlDbType.Smallint) { Value = userModelKey is null ? DBNull.Value : (short)userModelKey.Version });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_hint", NpgsqlDbType.Text) { Value = userModelKey is null || keyHint is null ? DBNull.Value : keyHint });
        }

        private static async Task<int?> LockUserAsync(NpgsqlConnection npgsqlConnection, NpgsqlTransaction npgsqlTransaction, string email, int commandTimeout, CancellationToken cancellationToken)
        {
            await using NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.User} WHERE email = @email FOR UPDATE;", npgsqlConnection, npgsqlTransaction);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });
            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is int id ? id : null;
        }
    }
}
