using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class OperatingSystemComponent : BootComponent
    {
        public string PolicyStatus { get; set; } = "Compliant";
        public bool StartupApproved { get; set; } = true;

        public OperatingSystemComponent()
        {
            Name = "Windows 11 Pro";
            Version = "23H2 (Build 22631.388)";
            ComponentType = ComponentType.OperatingSystem;
            IsCritical = false;
            ExpectedHash = CalculateHashInternal("Windows_11_Pro_v23H2_Trusted");
            CurrentHash = ExpectedHash;
            Publisher = "Microsoft Corporation";
            Signature = new DigitalSignature
            {
                Publisher = "Microsoft Windows OS CA",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(3)
            };
        }

        public override VerificationStatus Verify()
        {
            RiskLevel = RiskLevel.Low;

            if (!StartupApproved)
            {
                RiskLevel = RiskLevel.Medium;
                return VerificationStatus.Invalid;
            }

            if (PolicyStatus != "Compliant")
            {
                RiskLevel = RiskLevel.Medium;
                return VerificationStatus.Invalid;
            }

            if (!CheckIntegrity())
            {
                RiskLevel = RiskLevel.High;
                return VerificationStatus.HashMismatch;
            }

            VerificationStatus = VerificationStatus.Valid;
            return VerificationStatus;
        }

        public bool ValidateSystemStartup() => StartupApproved && PolicyStatus == "Compliant";
        public bool CheckSystemPolicy() => PolicyStatus == "Compliant";
    }
}