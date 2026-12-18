namespace DiGi.User.PostgreSQL.Constants
{
    /// <summary>
    /// Provides the names of the indexes the code recognises in a database error.
    /// </summary>
    public static class IndexName
    {
        /// <summary>
        /// The unique index over the account and the name of a connected AI model.
        /// </summary>
        public const string UserModel_Name = "idx_" + TableName.UserModel + "_name";
    }
}
