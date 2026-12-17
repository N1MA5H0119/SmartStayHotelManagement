using BCrypt.Net;

namespace SmartStayHotelManagement.Helpers
{
    public static class PasswordHasher
    {
        private static int workFactor = 12;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password can't be empty...!", password);
            else
                return BCrypt.Net.BCrypt.EnhancedHashPassword(password, workFactor);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;
            else
            {
                try
                {
                    return BCrypt.Net.BCrypt.EnhancedVerify(password, storedHash);
                }
                catch (SaltParseException)
                {
                    return false;
                }
            }
        }
    }
}
