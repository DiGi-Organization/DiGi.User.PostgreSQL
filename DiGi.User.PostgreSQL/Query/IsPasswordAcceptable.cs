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
        /// <para>The list is read from beside the assembly on every call - a password is set rarely, so there is
        /// nothing to gain from keeping it in memory, and a deployment that replaces the file is picked up at once.
        /// A missing list refuses the password and is logged as an error: the list is part of the rule, and a
        /// deployment that lost it must not quietly be running a weaker one.</para>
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

            string? path = null;
            foreach (string directory in new string[] { AppContext.BaseDirectory, Path.GetDirectoryName(typeof(Query).Assembly.Location) ?? string.Empty })
            {
                string candidate = Path.Combine(directory, Constants.FileName.CommonPasswords);
                if (File.Exists(candidate))
                {
                    path = candidate;
                    break;
                }
            }

            if (path is null)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "The list of common passwords ({FileName}) is not beside the assembly; a new password is refused until the file is deployed", Constants.FileName.CommonPasswords);
                return false;
            }

            foreach (string line in File.ReadLines(path))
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
