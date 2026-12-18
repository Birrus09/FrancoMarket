using System;
using System.Text;
using System.Security.Cryptography;

static class Hash {
    public static string Encrypt256(string input)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = sha256.ComputeHash(bytes);
            StringBuilder builder = new StringBuilder();
            foreach (byte b in hashBytes)
            {
                builder.Append(b.ToString());
            }
            return builder.ToString();
        }
    }
}

