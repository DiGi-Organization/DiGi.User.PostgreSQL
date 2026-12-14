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
    }
}
