using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public abstract class BootComponent : IBootComponent
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Version { get; set; } = "1.0.0";
        public ComponentType ComponentType { get; protected set; }
        public string ExpectedHash { get; set; } = string.Empty;
        public string CurrentHash { get; set; } = string.Empty;
        public DigitalSignature? Signature { get; set; }
        public string Publisher { get; set; } = string.Empty;
        public VerificationStatus VerificationStatus { get; set; } = VerificationStatus.Unknown;
        public RiskLevel RiskLevel { get; set; } = RiskLevel.Low;
        public bool IsCritical { get; protected set; }

        public abstract VerificationStatus Verify();

        public virtual bool CheckIntegrity()
        {
            if (string.IsNullOrEmpty(CurrentHash) || string.IsNullOrEmpty(ExpectedHash))
                return false;
            return string.Equals(CurrentHash, ExpectedHash, StringComparison.OrdinalIgnoreCase);
        }

        protected virtual string CalculateHashInternal(string input)
        {
            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var bytes = System.Text.Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }
}