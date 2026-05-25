namespace SecureStartLab.Enums
{
    public enum VerificationStatus
    {
        Unknown,
        Valid,
        Invalid,
        MissingSignature,
        HashMismatch,
        RevokedCertificate,
        UntrustedPublisher
    }
}