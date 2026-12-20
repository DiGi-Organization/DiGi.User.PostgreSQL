namespace DiGi.User.PostgreSQL.Constants
{
    /// <summary>
    /// Provides constant values for PostgreSQL configuration file names.
    /// </summary>
    public static class FileName
    {
        /// <summary>
        /// The filename of the main PostgreSQL configuration file.
        /// </summary>
        public const string PostgreSQL_Main = "User_PostgreSQL_Main.conf";

        /// <summary>
        /// The filename of the local list of common passwords a new password is refused when it appears in
        /// (21 §5 point 7). One password per line, compared without regard to case; the file ships beside the
        /// assembly, so a deployment without it refuses every new password rather than quietly skipping the rule.
        /// </summary>
        public const string CommonPasswords = "CommonPasswords.txt";
    }
}
