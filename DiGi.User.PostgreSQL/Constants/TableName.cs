namespace DiGi.User.PostgreSQL.Constants
{
    /// <summary>
    /// Provides constant values for database table names used in the PostgreSQL User system.
    /// </summary>
    public static class TableName
    {
        /// <summary>
        /// The name of the user table. One row is a single user, addressed by its unique email.
        /// </summary>
        public const string User = "users";

        /// <summary>
        /// The name of the personal access token table. One row is one token of a user: its SHA-256 hash, never the secret, with its name, scope, expiry and revocation (<see cref="DiGi.User.Classes.UserAccessToken"/>).
        /// </summary>
        public const string UserAccessToken = "user_access_tokens";

        /// <summary>
        /// The name of the table of the AI models connected by users. One row is one connection of a user, with its key only in encrypted form (<see cref="DiGi.User.Classes.UserModel"/>).
        /// </summary>
        public const string UserModel = "user_model";

        /// <summary>
        /// The name of the assistant usage table. One row is one account's assistant usage of one kind of model on one day, in UTC (<see cref="DiGi.User.Classes.AssistantUsage"/>); own models and the operator's models are counted in separate rows.
        /// </summary>
        public const string AssistantUsage = "assistant_usage";

        /// <summary>
        /// The name of the assistant setting table. One row is one value of one assistant setting key, at one level: for everybody, the operator's value for one account, or the account's own value (<see cref="DiGi.User.Classes.AssistantSettingResult"/>). No row means no value at that level.
        /// </summary>
        public const string AssistantSetting = "assistant_setting";
    }
}
