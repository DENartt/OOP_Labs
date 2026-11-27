using System.Text.RegularExpressions;

namespace Lab3FormsSem1
{
    internal class Rules
    {
        public static void ValidateUsername(string username)
        {
            if (!Regex.IsMatch(username, @"^[A-Z]"))
                throw new UsernameException("Username must start with a capital letter");

            if (!Regex.IsMatch(username, @"^.{4,16}$"))
                throw new UsernameException("Username must be 4 to 16 characters long");

            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]+$"))
                throw new UsernameException("Username can only contain Latin letters, digits and '_'");
        }

        public static void ValidateEmail(string email)
        {
            if (!Regex.IsMatch(email, "@"))
                throw new EmailException("Email must contain the '@' symbol");

            if (!Regex.IsMatch(email, "^[^@]+@"))
                throw new EmailException("Enter the username part before '@'");

            if (!Regex.IsMatch(email, @"@[^@\.]+\.[^@\.]+$"))
                throw new EmailException("The domain part after '@' must contain a dot ('.')");
        }

        public static void ValidatePassword(string password)
        {
            if (!Regex.IsMatch(password, @"^VA"))
                throw new PasswordException("Password must start with 'VA'");

            if (!Regex.IsMatch(password, @"MOS$"))
                throw new PasswordException("Password must end with 'MOS'");

            if (!Regex.IsMatch(password, @"^VA.{5,}MOS$"))
                throw new PasswordException("There must be 5 to 12 characters between 'VA' and 'MOS'");

            if (!Regex.IsMatch(password, @"\d"))
                throw new PasswordException("Password must contain a digit");

            if (!Regex.IsMatch(password, @"[a-z]"))
                throw new PasswordException("Password must contain a lowercase letter");

            if (!Regex.IsMatch(password, @"[\W_]"))
                throw new PasswordException("Password must contain a special character");
        }
    }
}