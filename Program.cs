using System;

namespace SecureTokenAuth
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SECURE TOKEN AUTH DEMO ===");
            Console.WriteLine();

            // Generate a new token
            string token = TokenGenerator.GenerateToken(
                user: "alex",
                device: "WORKSTATION-01",
                level: 2,
                expiry: DateTime.UtcNow.AddDays(7)
            );

            Console.WriteLine("Generated Token:");
            Console.WriteLine(token);
            Console.WriteLine();

            // Validate token
            var (isValid, level) = LicenseValidator.Validate(token);

            Console.WriteLine(isValid
                ? $"✅ Token valid! Access level: {level}"
                : "❌ Invalid or expired token.");
        }
    }
}
