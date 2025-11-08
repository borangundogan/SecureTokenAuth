using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace SecureTokenAuth
{
    public static class LicenseValidator
    {
        private const string SecretKey = "OfflineSecureAuthKey123!";

        public static (bool isValid, int? level) Validate(string token)
        {
            var parts = token.Split('.');
            if (parts.Length != 2) return (false, null);

            string payload = parts[0];
            string signature = parts[1];

            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(SecretKey));
            string expectedSig = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(payload)));

            if (expectedSig != signature)
                return (false, null);

            var json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            var data = JsonSerializer.Deserialize<Payload>(json);

            if (DateTime.Parse(data.exp) < DateTime.UtcNow)
                return (false, null);

            return (true, data.level);
        }

        private class Payload
        {
            public string user { get; set; }
            public string device { get; set; }
            public int level { get; set; }
            public string exp { get; set; }
        }
    }
}
