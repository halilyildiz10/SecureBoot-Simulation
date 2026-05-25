using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class DigitalSignature
    {
        public string SignatureId { get; set; } = Guid.NewGuid().ToString();
        public string Issuer { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public bool IsValid { get; set; }
        public bool IsExpired { get; set; }
        public bool IsRevoked { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime ExpirationDate { get; set; }

        public VerificationStatus Validate()
        {
            if (IsRevoked) return VerificationStatus.RevokedCertificate;
            if (IsExpired) return VerificationStatus.Invalid;
            if (!IsValid) return VerificationStatus.Invalid;
            return VerificationStatus.Valid;
        }

        public void Revoke() => IsRevoked = true;
        public void Expire() => IsExpired = true;

        public string GetSignatureStatus()
        {
            if (IsRevoked) return "Revoked";
            if (IsExpired) return "Expired";
            if (!IsValid) return "Invalid";
            return "Valid";
        }
    }
}