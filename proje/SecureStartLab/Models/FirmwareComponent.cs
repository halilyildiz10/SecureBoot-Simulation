using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class FirmwareComponent : BootComponent
    {
        public bool IsSecureBootEnabled { get; set; } = true;
        public bool HasValidUEFIKeys { get; set; } = true;

        public FirmwareComponent()
        {
            Name = "UEFI Firmware";
            Version = "2.5";
            ComponentType = ComponentType.Firmware;
            IsCritical = true;
            ExpectedHash = CalculateHashInternal("UEFI_Firmware_v2.5_Trusted");
            CurrentHash = ExpectedHash;
            Publisher = "Trusted Firmware Vendor";
            Signature = new DigitalSignature
            {
                Publisher = "Microsoft UEFI CA",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(5)
            };
        }

        public override VerificationStatus Verify()
        {
            RiskLevel = RiskLevel.Low;

            if (!IsSecureBootEnabled)
            {
                RiskLevel = RiskLevel.High;
                return VerificationStatus.Invalid;
            }

            if (!HasValidUEFIKeys)
            {
                RiskLevel = RiskLevel.Medium;
                return VerificationStatus.UntrustedPublisher;
            }

            if (Signature == null)
            {
                RiskLevel = RiskLevel.Critical;
                return VerificationStatus.MissingSignature;
            }

            if (!CheckIntegrity())
            {
                RiskLevel = RiskLevel.Critical;
                return VerificationStatus.HashMismatch;
            }

            var sigStatus = Signature.Validate();
            if (sigStatus != VerificationStatus.Valid)
            {
                RiskLevel = RiskLevel.High;
                return sigStatus;
            }

            VerificationStatus = VerificationStatus.Valid;
            RiskLevel = RiskLevel.Low;
            return VerificationStatus;
        }

        public bool CheckSecureBootEnabled() => IsSecureBootEnabled;
        public bool ValidateUEFIKeys() => HasValidUEFIKeys;
    }
}