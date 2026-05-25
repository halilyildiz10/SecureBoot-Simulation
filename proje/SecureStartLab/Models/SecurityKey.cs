namespace SecureStartLab.Models
{
    public class SecurityKey
    {
        public string KeyId { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string KeyType { get; set; } = string.Empty;
        public bool IsTrusted { get; set; }
        public bool IsRevoked { get; set; }

        public void TrustKey() => IsTrusted = true;
        public void RevokeKey() => IsRevoked = true;
        public bool ValidateKey() => IsTrusted && !IsRevoked;
    }
}