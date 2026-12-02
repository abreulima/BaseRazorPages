using System.Security.Cryptography;
using System.Text;

namespace Helpers
{
    public class HashHelper
    {
        public static string GenerateHash(string password)
        {
            byte[] passowordInBytes = Encoding.UTF8.GetBytes(password);
            
            MD5 md5 = MD5.Create();
            byte[] hashedPassword = md5.ComputeHash(passowordInBytes);
          
            return Convert.ToHexString(hashedPassword).ToLower();
        }

        public static bool VerifyHash(string password, string hash)
        {
            return password == hash;
        }

    }
}
