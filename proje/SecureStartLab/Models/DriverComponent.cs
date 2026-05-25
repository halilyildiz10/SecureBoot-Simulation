using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class DriverComponent : BootComponent
    {
        public string DriverType { get; set; } = "System";
        public bool IsCriticalDriver { get; set; }

        public DriverComponent()
        {
            Name = "HAL (Hardware Abstraction Layer)";
            Version = "10.0.22631.1";
            ComponentType = ComponentType.Driver;
            IsCritical = false;
            ExpectedHash = CalculateHashInternal("HAL_Driver_v10.0_Trusted");
            CurrentHash = ExpectedHash;
            Publisher = "Microsoft Corporation";
            Signature = new DigitalSignature
            {
                Publisher = "Microsoft Windows Hardware Compatibility Publisher",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(2)
            };
        }

        public void SetAsCritical() => IsCriticalDriver = true;

        public override VerificationStatus Verify()
        {
            RiskLevel = RiskLevel.Low;

            if (Signature == null)
            {
                RiskLevel = IsCriticalDriver ? RiskLevel.High : RiskLevel.Medium;
                return VerificationStatus.MissingSignature;
            }

            if (!CheckIntegrity())
            {
                RiskLevel = IsCriticalDriver ? RiskLevel.High : RiskLevel.Medium;
                return VerificationStatus.HashMismatch;
            }

            var sigStatus = Signature.Validate();
            if (sigStatus != VerificationStatus.Valid)
            {
                RiskLevel = IsCriticalDriver ? RiskLevel.High : RiskLevel.Medium;
                return sigStatus;
            }

            VerificationStatus = VerificationStatus.Valid;
            return VerificationStatus;
        }

        public VerificationStatus CheckDriverTrustLevel()
        {
            if (!Signature?.IsValid ?? true) return VerificationStatus.UntrustedPublisher;
            return VerificationStatus.Valid;
        }
    }
}