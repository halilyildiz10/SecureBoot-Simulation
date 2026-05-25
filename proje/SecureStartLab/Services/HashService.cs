using System.Security.Cryptography;
using System.Text;
using SecureStartLab.Models;

namespace SecureStartLab.Services
{
    public class HashService
    {
        public string GenerateSHA256(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }

        public bool CompareHash(string expected, string actual)
        {
            return string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);
        }

        public HashResult ComputeHash(string input, string expectedHash)
        {
            var result = new HashResult
            {
                Algorithm = "SHA-256",
                OriginalValue = input,
                CalculatedHash = GenerateSHA256(input),
                ExpectedHash = expectedHash
            };
            result.Compare();
            return result;
        }

        public string GenerateFakeHashForSimulation(string componentName)
        {
            var random = new Random();
            var bytes = new byte[32];
            random.NextBytes(bytes);
            return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
        }

        public bool SimulateHashMismatch()
        {
            return new Random().Next(100) < 15;
        }
    }
}