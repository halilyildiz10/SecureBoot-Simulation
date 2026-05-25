using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public interface IBootComponent
    {
        string Id { get; }
        string Name { get; }
        string Version { get; }
        ComponentType ComponentType { get; }
        string ExpectedHash { get; set; }
        string CurrentHash { get; set; }
        DigitalSignature? Signature { get; set; }
        string Publisher { get; set; }
        VerificationStatus VerificationStatus { get; set; }
        RiskLevel RiskLevel { get; set; }
        bool IsCritical { get; }

        VerificationStatus Verify();
        bool CheckIntegrity();
    }
}