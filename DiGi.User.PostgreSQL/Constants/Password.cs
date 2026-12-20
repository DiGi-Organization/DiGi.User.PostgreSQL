namespace DiGi.User.PostgreSQL.Constants
{
    /// <summary>
    /// Provides the PBKDF2 parameters new password credentials are derived with.
    /// </summary>
    public static class Password
    {
        /// <summary>
        /// The number of PBKDF2-HMAC-SHA256 iterations a new credential is stretched over, per the OWASP password
        /// storage guidance.
        /// <para>This value applies to credentials being created. Verification uses the iteration count stored on the
        /// credential itself, so raising this number costs nothing to the credentials already written.</para>
        /// </summary>
        public const int Iterations = 210000;

        /// <summary>
        /// The length in bytes of the random salt generated for a new credential.
        /// </summary>
        public const int SaltSize = 16;

        /// <summary>
        /// The length in bytes of the derived key stored as the password hash.
        /// </summary>
        public const int HashSize = 32;

        /// <summary>
        /// The fewest characters a new password may have (21 §5 point 7). No composition rule is applied:
        /// length, the address and the common-password list are the whole rule.
        /// </summary>
        public const int MinimumLength = 12;

        /// <summary>
        /// The most characters a new password may have (21 §5 point 7). The bound keeps a submitted value
        /// from costing the derivation an unbounded stretch.
        /// </summary>
        public const int MaximumLength = 128;
    }
}