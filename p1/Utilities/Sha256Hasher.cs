using System.Runtime.Serialization.Formatters;
using System.Security.Cryptography;
using System.Text;

namespace project1MVC.Utilities
{
    public class Sha256Hasher
    {
        public static string ComputeHash(string input)
        {
            using (SHA256 Sha256= SHA256.Create())
            {
                byte[]inputBytes = Encoding.UTF8.GetBytes(input);
                byte[]hashBytes = Sha256.ComputeHash(inputBytes);
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                builder.Append(hashBytes[i].ToString("*2"));
                
                return builder.ToString();
                
            }
        }
    }
}
