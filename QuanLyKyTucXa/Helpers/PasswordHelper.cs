// Helpers/PasswordHelper.cs
using System.Security.Cryptography;
using System.Text;

namespace QuanLyKyTucXa.Helpers
{
    public class PasswordHelper
    {
        public static string ToSHA256(string str)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(str));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}