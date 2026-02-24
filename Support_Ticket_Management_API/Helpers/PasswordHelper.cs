using BCrypt.Net;
using DocumentFormat.OpenXml.Math;

namespace Support_Ticket_Management_API.Helpers
{
    public class PasswordHelper
    {
        public static string Hash (string password)

        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool Verify(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}
