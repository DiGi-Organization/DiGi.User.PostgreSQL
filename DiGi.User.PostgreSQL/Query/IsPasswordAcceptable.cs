using System;
using System.IO;

namespace DiGi.User.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reports whether a proposed new password may be stored, applying the whole rule of 21 §5 point 7 in one
        /// place so the API and the tray refuse exactly the same passwords: at least
        /// <see cref="Constants.Password.MinimumLength"/> and at most <see cref="Constants.Password.MaximumLength"/>
        /// characters, no composition rule, refused when it contains the address of the account it is set for, and
        /// refused when it is in the local list of common passwords.
        /// <para>Existing passwords are not re-checked: the rule applies to a password being set, never to one already
        /// stored, so a password that was fine before this rule existed still signs in (21 §5 point 7).</para>
        /// <para>The list is packed into this assembly rather than shipped beside it, so every host that sets a
        /// password reads the same one: a host that references this project by <c>HintPath</c> receives no sidecar
        /// file at all (<c>Coding - Host Dependencies.md</c> §2), and a list that is absent refuses every password.
        /// It is read on every call - a password is set rarely, so there is nothing to gain from keeping it in
        /// memory. The source of the list is <c>files/CommonPasswords.txt</c> in this repository: changing it means
        /// changing that file and rebuilding, so a change to what counts as a common password goes through a build
        /// like any other rule.</para>
        /// <para>A list that cannot be read refuses the password and is logged as an error: the list is part of the
        /// rule, and a build that lost it must not quietly be running a weaker one.</para>
        /// </summary>
        /// <param name="password">The plain text password proposed. This value can be null.</param>
        /// <param name="email">The address of the account the password is set for; a password containing it is refused. This value can be null, in which case that part of the rule cannot be applied.</param>
        /// <returns>True when the password may be stored; otherwise, false.</returns>
        public static bool IsPasswordAcceptable(string? password, string? email)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < Constants.Password.MinimumLength || password.Length > Constants.Password.MaximumLength)
            {
                return false;
            }

            // The whole address has to appear, without regard to case: a password that merely shares a fragment
            // of it is not refused on this rule, and a password that spells it out is.
            if (!string.IsNullOrWhiteSpace(email) && password.Contains(email.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // Read from the assembly itself rather than from a file beside it: a host that references this project
            // by HintPath receives no sidecar file (Coding - Host Dependencies.md 2), and a list that is not there
            // refuses every password - so the list ships with the rule it enforces.
            using Stream? stream = typeof(Query).Assembly.GetManifestResourceStream(Constants.FileName.CommonPasswords);
            if (stream is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The list of common passwords ({FileName}) is not packed into the assembly; a new password is refused until it is", Constants.FileName.CommonPasswords);
                return false;
            }

            using StreamReader streamReader = new(stream);
            foreach (string line in streamReader.ReadToEnd().Split('\n'))
            {
                if (string.Equals(password, line.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
