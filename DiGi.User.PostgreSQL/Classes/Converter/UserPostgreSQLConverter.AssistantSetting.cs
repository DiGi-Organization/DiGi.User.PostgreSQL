using DiGi.User.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.PostgreSQL.Classes
{
    using AssistantSettingChange = User.Enums.AssistantSettingChange;
    using AssistantSettingResult = User.Classes.AssistantSettingResult;
    using AssistantSettingSource = User.Enums.AssistantSettingSource;

    public partial class UserPostgreSQLConverter
    {
        /// <summary>
        /// Asynchronously gives the effective value of every assistant setting key for one account, and where it comes from (24 §1): the operator's value for this account, else the one for everybody, else the default - then the stricter of that and the account's own value. The account's own value is kept as typed and counts only when it is strictly the stricter one, so it counts again when a raised limit passes it.
        /// <para>Every key of the list in code answers, with its range beside the value, so a caller can show the limit, its range and the value the user typed without a second read. No row at a level means no value at that level; a stored value outside its range counts as the nearest end of the range and is logged at Error; a row whose value is NULL and a source nobody knows count as no value; a row of a key the list does not know is ignored.</para>
        /// <para>A table that does not exist yet reads as no rows at all, because no row means no value at any level. A table that exists but cannot be read is an error to the caller and never a default: a limit that cannot be read must refuse the next message rather than open it (24 §7 rule 9). An account that does not exist reads the defaults, because it has no rows at any level.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>One result per key of the list in code, or null when an argument was missing.</returns>
        public static async Task<List<AssistantSettingResult>?> GetAssistantSettingsAsync(NpgsqlConnection? npgsqlConnection, string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            int? userId = null;
            Dictionary<string, long> platformValues = [];
            Dictionary<string, long> accountValues = [];
            Dictionary<string, long> ownValues = [];

            try
            {
                await using (NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.User} WHERE email = @email;", npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

                    object? scalar = await npgsqlCommand.ExecuteScalarAsync(cancellationToken);
                    if (scalar is int id)
                    {
                        userId = id;
                    }
                }

                // Only the value for everybody (user_id NULL) and this account's own rows.
                await using (NpgsqlCommand npgsqlCommand = new($"SELECT key, source, user_id, value FROM {Constants.TableName.AssistantSetting} WHERE user_id IS NULL OR user_id = @user_id;", npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    while (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        string? key_Row = npgsqlDataReader.GetString(0);
                        AssistantSettingSource source_Row = User.Query.AssistantSettingSource(npgsqlDataReader.GetInt16(1));
                        int? userId_Row = npgsqlDataReader.IsDBNull(2) ? null : npgsqlDataReader.GetInt32(2);
                        long? value_Row = npgsqlDataReader.IsDBNull(3) ? null : npgsqlDataReader.GetInt64(3);

                        // A row whose value is NULL counts as no value at its level; a key the list does not
                        // know and a source nobody knows are ignored, because the list in code is the contract.
                        if (value_Row is not long value_Unclamped || string.IsNullOrWhiteSpace(key_Row))
                        {
                            continue;
                        }

                        AssistantSettingDefinition? definition_Row = FindAssistantSettingDefinition(key_Row);
                        if (definition_Row is null || source_Row is AssistantSettingSource.Undefined)
                        {
                            continue;
                        }

                        // The row has to belong to the level it claims: Platform is the value for everybody and
                        // has no account, Account and User are this account's rows, so a stray row never reaches
                        // the rule.
                        bool belongs = source_Row switch
                        {
                            AssistantSettingSource.Platform => userId_Row is null,
                            _ => userId_Row == userId && userId is not null,
                        };

                        if (!belongs)
                        {
                            continue;
                        }

                        long value_Clamped = ClampAssistantSettingValue(value_Unclamped, definition_Row, source_Row, userId_Row);
                        if (source_Row is AssistantSettingSource.Platform)
                        {
                            platformValues[key_Row] = value_Clamped;
                        }
                        else if (source_Row is AssistantSettingSource.Account)
                        {
                            accountValues[key_Row] = value_Clamped;
                        }
                        else
                        {
                            ownValues[key_Row] = value_Clamped;
                        }
                    }
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                // The table does not exist yet: no row means no value at any level, and this read creates
                // nothing. A table that exists but cannot be read has already left this method as its error,
                // never as the defaults below (24 §7 rule 9).
            }

            // The rule of 24 §1 over the rows just read and the list in code: the allowed value is the
            // operator's value for this account, else the one for everybody, else the default, and the
            // effective value is the stricter of the allowed value and the account's own value. An own value
            // equal to the allowed one is kept as typed but changes nothing, so the tie answers the level the
            // allowed value comes from.
            List<AssistantSettingResult> result = [];
            foreach (AssistantSettingDefinition definition in User.Create.AssistantSettingDefinitions())
            {
                string key = definition.Key ?? string.Empty;

                long allowed = definition.DefaultValue;
                AssistantSettingSource allowedSource = AssistantSettingSource.Undefined;
                if (platformValues.TryGetValue(key, out long platformValue))
                {
                    allowed = platformValue;
                    allowedSource = AssistantSettingSource.Platform;
                }

                if (accountValues.TryGetValue(key, out long accountValue))
                {
                    allowed = accountValue;
                    allowedSource = AssistantSettingSource.Account;
                }

                long? ownValue = ownValues.TryGetValue(key, out long own) ? own : null;
                long? platformStored = platformValues.TryGetValue(key, out long platformStored_Value) ? platformStored_Value : null;
                long? accountStored = accountValues.TryGetValue(key, out long accountStored_Value) ? accountStored_Value : null;

                long value = allowed;
                AssistantSettingSource source = allowedSource;
                if (ownValue is long own_Strict && own_Strict < allowed)
                {
                    value = own_Strict;
                    source = AssistantSettingSource.User;
                }

                result.Add(new AssistantSettingResult(definition.Key, value, source, allowed, platformStored, accountStored, ownValue, definition.DefaultValue, definition.Minimum, definition.Maximum));
            }

            return result;
        }

        /// <summary>
        /// Asynchronously gives the effective value of every assistant setting key for one account, automatically managing the connection.
        /// </summary>
        /// <param name="email">The email of the account.</param>
        /// <param name="commandTimeout">The timeout in seconds for the command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statement.</param>
        /// <returns>One result per key of the list in code, or null when an argument was missing or no connection could be established.</returns>
        public async Task<List<AssistantSettingResult>?> GetAssistantSettingsAsync(string? email, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await GetAssistantSettingsAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously stores one value of one assistant setting key at one level: the value for everybody, the operator's value for one account, or the account's own value.
        /// <para>A value outside the range of the key is refused with <see cref="AssistantSettingChange.OutOfRange"/>, and the range itself is in the list in code, so the caller can name it in the refusal. The account's own value is refused with <see cref="AssistantSettingChange.AboveAllowed"/> when it would be looser than the allowed one (the operator's value for this account, else the one for everybody, else the default); an equal value is kept as typed, and a stricter one never loses what it was typed as. The row is written in one insert-or-add, keeping the value before this change in <c>previous_value</c>.</para>
        /// <para>Every change is logged with the key, the source, the account id, the old and the new value and the time (24 §7 rule 6). Writing the value that is already stored changes nothing and leaves no log line.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="key">The key, from the list in code.</param>
        /// <param name="source">Who the value is for: <see cref="AssistantSettingSource.Platform"/> for everybody without an account, <see cref="AssistantSettingSource.Account"/> or <see cref="AssistantSettingSource.User"/> for one account.</param>
        /// <param name="email">The email of the account; empty only for the value for everybody.</param>
        /// <param name="value">The value to store, inside the range of the key.</param>
        /// <param name="reason">The operator's note about the change, or null; stored with the row and logged with the line.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="AssistantSettingChange.Done"/>, or why nothing was stored.</returns>
        public static async Task<AssistantSettingChange> SetAssistantSettingAsync(
            NpgsqlConnection? npgsqlConnection,
            string? key,
            AssistantSettingSource source,
            string? email,
            long value,
            string? reason,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(key))
            {
                return AssistantSettingChange.Undefined;
            }

            if (source is not (AssistantSettingSource.Platform or AssistantSettingSource.Account or AssistantSettingSource.User) || (source is AssistantSettingSource.Platform) != string.IsNullOrWhiteSpace(email))
            {
                return AssistantSettingChange.Undefined;
            }

            if (FindAssistantSettingDefinition(key) is not AssistantSettingDefinition definition)
            {
                return AssistantSettingChange.UnknownKey;
            }

            if (value < definition.Minimum || value > definition.Maximum)
            {
                return AssistantSettingChange.OutOfRange;
            }

            if (!await npgsqlConnection.TableAsync_AssistantSetting(commandTimeout, cancellationToken))
            {
                return AssistantSettingChange.Undefined;
            }

            int? userId = null;
            if (source is not AssistantSettingSource.Platform)
            {
                if (await GetUserIdAsync(npgsqlConnection, email, commandTimeout, cancellationToken) is not int id)
                {
                    return AssistantSettingChange.NotFound;
                }

                userId = id;
            }

            // The account's own value can only be stricter than the allowed one. An equal value is kept as
            // typed (it changes nothing), a looser one is refused rather than stored.
            if (source is AssistantSettingSource.User)
            {
                List<AssistantSettingResult>? assistantSettingResults = await GetAssistantSettingsAsync(npgsqlConnection, email, commandTimeout, cancellationToken);
                AssistantSettingResult? assistantSettingResult = FindAssistantSettingResult(assistantSettingResults, key);
                if (assistantSettingResult is null)
                {
                    return AssistantSettingChange.UnknownKey;
                }

                if (value > assistantSettingResult.Allowed)
                {
                    return AssistantSettingChange.AboveAllowed;
                }
            }

            // One insert-or-add: the value before this change is kept in previous_value, so the log line below
            // names both values without a second read and without a window between the two.
            string commandText = $@"
                INSERT INTO {Constants.TableName.AssistantSetting} (key, source, user_id, value, previous_value, effective_at, reason, updated_at)
                VALUES (@key, @source, @user_id, @value, NULL, now(), @reason, now())
                ON CONFLICT (key, source, user_id) DO UPDATE
                SET value = EXCLUDED.value,
                    previous_value = {Constants.TableName.AssistantSetting}.value,
                    effective_at = now(),
                    reason = EXCLUDED.reason,
                    updated_at = now()
                RETURNING value, previous_value;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key", NpgsqlDbType.Text) { Value = key });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("source", NpgsqlDbType.Smallint) { Value = (short)source });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("value", NpgsqlDbType.Bigint) { Value = value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Text) { Value = (object?)reason ?? DBNull.Value });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return AssistantSettingChange.NotFound;
                }

                long? value_Previous = npgsqlDataReader.IsDBNull(1) ? null : npgsqlDataReader.GetInt64(1);

                if (value_Previous != value)
                {
                    Serilog.Modify.Log("{Method}: setting {Key} of {Source} for account {UserId} changed from {PreviousValue} to {Value}; reason {Reason}", nameof(SetAssistantSettingAsync), key, source, userId?.ToString(CultureInfo.InvariantCulture) ?? "everybody", value_Previous?.ToString(CultureInfo.InvariantCulture) ?? "none", value.ToString(CultureInfo.InvariantCulture), reason ?? "none");
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                // The account was deleted between the id read and the write; nothing is stored for it.
                return AssistantSettingChange.NotFound;
            }

            return AssistantSettingChange.Done;
        }

        /// <summary>
        /// Asynchronously stores one value of one assistant setting key at one level, automatically managing the connection.
        /// </summary>
        /// <param name="key">The key, from the list in code.</param>
        /// <param name="source">Who the value is for.</param>
        /// <param name="email">The email of the account; empty only for the value for everybody.</param>
        /// <param name="value">The value to store, inside the range of the key.</param>
        /// <param name="reason">The operator's note about the change, or null.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="AssistantSettingChange.Done"/>, or why nothing was stored.</returns>
        public async Task<AssistantSettingChange> SetAssistantSettingAsync(
            string? key,
            AssistantSettingSource source,
            string? email,
            long value,
            string? reason,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            // The database itself, not just the table: a connection to an absent database fails to open before
            // any statement runs, so this is the only place a write path can bring one into existence.
            if (!await CreateDatabaseAsync())
            {
                return AssistantSettingChange.Undefined;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return AssistantSettingChange.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await SetAssistantSettingAsync(npgsqlConnection, key, source, email, value, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asynchronously takes one level's value of one assistant setting away, by deleting its row: the level falls back to the value above it, or to the default. Resetting a level that already has no value is done and changes nothing.
        /// <para>Every change is logged with the key, the source, the account id, the old value and the time (24 §7 rule 6); a reset that finds no row leaves no log line.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="key">The key, from the list in code.</param>
        /// <param name="source">Who the value is for: <see cref="AssistantSettingSource.Platform"/> for everybody without an account, <see cref="AssistantSettingSource.Account"/> or <see cref="AssistantSettingSource.User"/> for one account.</param>
        /// <param name="email">The email of the account; empty only for the value for everybody.</param>
        /// <param name="reason">The operator's note about the change, or null; logged with the line.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="AssistantSettingChange.Done"/>, or why nothing was reset.</returns>
        public static async Task<AssistantSettingChange> ResetAssistantSettingAsync(
            NpgsqlConnection? npgsqlConnection,
            string? key,
            AssistantSettingSource source,
            string? email,
            string? reason,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(key))
            {
                return AssistantSettingChange.Undefined;
            }

            if (source is not (AssistantSettingSource.Platform or AssistantSettingSource.Account or AssistantSettingSource.User) || (source is AssistantSettingSource.Platform) != string.IsNullOrWhiteSpace(email))
            {
                return AssistantSettingChange.Undefined;
            }

            if (FindAssistantSettingDefinition(key) is not AssistantSettingDefinition)
            {
                return AssistantSettingChange.UnknownKey;
            }

            if (!await npgsqlConnection.TableAsync_AssistantSetting(commandTimeout, cancellationToken))
            {
                return AssistantSettingChange.Undefined;
            }

            int? userId = null;
            if (source is not AssistantSettingSource.Platform)
            {
                if (await GetUserIdAsync(npgsqlConnection, email, commandTimeout, cancellationToken) is not int id)
                {
                    return AssistantSettingChange.NotFound;
                }

                userId = id;
            }

            // IS NOT DISTINCT FROM: the value for everybody has no account, and its row has to match itself.
            string commandText = $@"
                DELETE FROM {Constants.TableName.AssistantSetting}
                WHERE key = @key AND source = @source AND user_id IS NOT DISTINCT FROM @user_id
                RETURNING value;";

            try
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key", NpgsqlDbType.Text) { Value = key });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("source", NpgsqlDbType.Smallint) { Value = (short)source });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    long? value_Previous = npgsqlDataReader.IsDBNull(0) ? null : npgsqlDataReader.GetInt64(0);
                    Serilog.Modify.Log("{Method}: setting {Key} of {Source} for account {UserId} changed from {PreviousValue} to none; reason {Reason}", nameof(ResetAssistantSettingAsync), key, source, userId?.ToString(CultureInfo.InvariantCulture) ?? "everybody", value_Previous?.ToString(CultureInfo.InvariantCulture) ?? "none", reason ?? "none");
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.ForeignKeyViolation)
            {
                // The account was deleted between the id read and the delete; it has no rows to reset.
                return AssistantSettingChange.NotFound;
            }

            return AssistantSettingChange.Done;
        }

        /// <summary>
        /// Asynchronously takes one level's value of one assistant setting away, automatically managing the connection.
        /// </summary>
        /// <param name="key">The key, from the list in code.</param>
        /// <param name="source">Who the value is for.</param>
        /// <param name="email">The email of the account; empty only for the value for everybody.</param>
        /// <param name="reason">The operator's note about the change, or null.</param>
        /// <param name="commandTimeout">The timeout in seconds for each command. A value of 0 disables the timeout.</param>
        /// <param name="cancellationToken">The token that cancels the statements.</param>
        /// <returns><see cref="AssistantSettingChange.Done"/>, or why nothing was reset.</returns>
        public async Task<AssistantSettingChange> ResetAssistantSettingAsync(
            string? key,
            AssistantSettingSource source,
            string? email,
            string? reason,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            // The database itself, not just the table: a connection to an absent database fails to open before
            // any statement runs, so this is the only place a write path can bring one into existence.
            if (!await CreateDatabaseAsync())
            {
                return AssistantSettingChange.Undefined;
            }

            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return AssistantSettingChange.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await ResetAssistantSettingAsync(npgsqlConnection, key, source, email, reason, commandTimeout, cancellationToken);
        }

        private static AssistantSettingDefinition? FindAssistantSettingDefinition(string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            foreach (AssistantSettingDefinition definition in User.Create.AssistantSettingDefinitions())
            {
                if (string.Equals(definition.Key, key, StringComparison.Ordinal))
                {
                    return definition;
                }
            }

            return null;
        }

        private static AssistantSettingResult? FindAssistantSettingResult(List<AssistantSettingResult>? assistantSettingResults, string? key)
        {
            if (assistantSettingResults is null || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            foreach (AssistantSettingResult assistantSettingResult in assistantSettingResults)
            {
                if (string.Equals(assistantSettingResult.Key, key, StringComparison.Ordinal))
                {
                    return assistantSettingResult;
                }
            }

            return null;
        }

        private static async Task<int?> GetUserIdAsync(NpgsqlConnection npgsqlConnection, string? email, int commandTimeout, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.User} WHERE email = @email;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = email });

            object? scalar = await npgsqlCommand.ExecuteScalarAsync(cancellationToken);
            return scalar is int id ? id : null;
        }

        private static long ClampAssistantSettingValue(long value, AssistantSettingDefinition definition, AssistantSettingSource source, int? userId)
        {
            string key = definition.Key ?? "none";
            string account = userId?.ToString(CultureInfo.InvariantCulture) ?? "everybody";

            if (value < definition.Minimum)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the stored value {Value} of {Key} of {Source} for account {UserId} is below its range {Minimum} to {Maximum}; it counts as {Clamped}", nameof(GetAssistantSettingsAsync), value, key, source, account, definition.Minimum, definition.Maximum, definition.Minimum);
                return definition.Minimum;
            }

            if (value > definition.Maximum)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the stored value {Value} of {Key} of {Source} for account {UserId} is above its range {Minimum} to {Maximum}; it counts as {Clamped}", nameof(GetAssistantSettingsAsync), value, key, source, account, definition.Minimum, definition.Maximum, definition.Maximum);
                return definition.Maximum;
            }

            return value;
        }
    }
}
