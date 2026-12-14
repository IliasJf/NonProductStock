using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace NonProductStock
{
    /// <summary>Signing in and setting passwords. LINQ to SQL sends every value as a parameter.</summary>
    public static class Accounts
    {
        public const int MinPasswordLength = 8;

        public static bool Any()
        {
            using (var db = new NonProductDataContext())
            {
                return db.Users.Any();
            }
        }

        /// <summary>
        /// True when the username and password match. A password still stored as plain text
        /// (added by hand in SQL, or from before 2026) is replaced by a hash at this sign-in.
        /// </summary>
        public static bool SignIn(string username, string password)
        {
            using (var db = new NonProductDataContext())
            {
                var matches = db.Users.Where(u => u.username == (username ?? "")).Take(2).ToList();
                if (matches.Count != 1)
                {
                    Passwords.Hash(password ?? "");  // take the same time whether or not the account exists
                    return false;
                }
                var user = matches[0];
                if (!Passwords.Verify(password, user.password))
                    return false;
                if (Passwords.NeedsUpgrade(user.password))
                {
                    user.password = Passwords.Hash(password);
                    db.SubmitChanges();
                }
                return true;
            }
        }

        public static void Create(string username, string password)
        {
            using (var db = new NonProductDataContext())
            {
                if (db.Users.Any(u => u.username == username))
                    throw new InvalidOperationException("That username already exists.");
                db.Users.InsertOnSubmit(new Users { username = username, password = Passwords.Hash(password) });
                db.SubmitChanges();
            }
        }

        public static void SetPassword(string username, string password)
        {
            using (var db = new NonProductDataContext())
            {
                foreach (var user in db.Users.Where(u => u.username == username))
                    user.password = Passwords.Hash(password);
                db.SubmitChanges();
            }
        }
    }

    /// <summary>Salted PBKDF2-SHA256 password hashes: "pbkdf2$iterations$salt$hash" (Base64).</summary>
    public static class Passwords
    {
        public const int Iterations = 100000;
        const string Prefix = "pbkdf2$";
        const string TemporaryAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

        public static string Hash(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return Prefix + Iterations + "$" + Convert.ToBase64String(salt) + "$"
                + Convert.ToBase64String(Derive(password ?? "", salt, Iterations, 32));
        }

        public static bool Verify(string password, string stored)
        {
            if (password == null || string.IsNullOrEmpty(stored))
                return false;
            if (!stored.StartsWith(Prefix, StringComparison.Ordinal))
            {
                // An account from before passwords were hashed.
                return FixedTimeEquals(Encoding.UTF8.GetBytes(password), Encoding.UTF8.GetBytes(stored));
            }
            string[] parts = stored.Split('$');
            int iterations;
            if (parts.Length != 4 || !int.TryParse(parts[1], out iterations) || iterations < 1)
                return false;
            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                return expected.Length > 0 && FixedTimeEquals(Derive(password, salt, iterations, expected.Length), expected);
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        /// <summary>True for a plain-text password or a hash made with fewer iterations than today.</summary>
        public static bool NeedsUpgrade(string stored)
        {
            if (string.IsNullOrEmpty(stored) || !stored.StartsWith(Prefix, StringComparison.Ordinal))
                return true;
            string[] parts = stored.Split('$');
            int iterations;
            return parts.Length != 4 || !int.TryParse(parts[1], out iterations) || iterations < Iterations;
        }

        /// <summary>A random 12-character password without look-alike characters (no 0/O, 1/l/I).</summary>
        public static string NewTemporary()
        {
            var result = new StringBuilder(12);
            var one = new byte[1];
            int limit = 256 - (256 % TemporaryAlphabet.Length);  // reject values that would favour some characters
            using (var rng = RandomNumberGenerator.Create())
            {
                while (result.Length < 12)
                {
                    rng.GetBytes(one);
                    if (one[0] < limit)
                        result.Append(TemporaryAlphabet[one[0] % TemporaryAlphabet.Length]);
                }
            }
            return result.ToString();
        }

        static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            using (var kdf = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return kdf.GetBytes(length);
            }
        }

        static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;
            int difference = 0;
            for (int i = 0; i < a.Length; i++)
                difference |= a[i] ^ b[i];
            return difference == 0;
        }
    }
}
