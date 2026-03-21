using System.Security.Cryptography;
using System.Text;

namespace WebsiteBlockerUltimate
{
    public static class SecurityManager
    {
        public static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(input))
            );
        }

        public static bool Verify(string input, string hash)
        {
            return Hash(input) == hash;
        }
    }
}
