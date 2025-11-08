using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SecureTokenAuth
{
    public static class TokenGenerator
    {
        private const string SecretKey = "OfflineSecureAuthKey123!";

        public static string GenerateToken(string user, string device, int level, DateTime expiry)
        {
            var payload = new
            {
                user,
                device,
                level,
                exp = expiry.ToString("yyyy-MM-dd")
            };

            string json = JsonSerializer.Serialize(payload);
            string base64Payload = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            string signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(base64Payload)));

            return $"{base64Payload}.{signature}";
        }
    }
}
