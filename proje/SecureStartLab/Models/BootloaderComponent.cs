using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class BootloaderComponent : BootComponent
    {
        public string BootPath { get; set; } = "EFI\\Microsoft\\Boot\\Bootmgfw.efi";
        public bool IsBootPathValid { get; set; } = true;

        public BootloaderComponent()
        {
            Name = "Windows Boot Manager";
            Version = "10.0.22631.1";
            ComponentType = ComponentType.Bootloader;
            IsCritical = true;
            ExpectedHash = CalculateHashInternal("Windows_Boot_Manager_v10.0_Trusted");
            CurrentHash = ExpectedHash;
            Publisher = "Microsoft Corporation";
            Signature = new DigitalSignature
            {
                Publisher = "Microsoft Windows UEFI CA",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(3)
            };
        }

        public override VerificationStatus Verify()
        {
            RiskLevel = RiskLevel.Low;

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

            if (!IsBootPathValid)
            {
                RiskLevel = RiskLevel.Medium;
                return VerificationStatus.Invalid;
            }

            VerificationStatus = VerificationStatus.Valid;
            RiskLevel = RiskLevel.Low;
            return VerificationStatus;
        }

        public bool ValidateBootPath() => IsBootPathValid && !string.IsNullOrEmpty(BootPath);
        public bool CheckBootloaderSignature() => Signature?.IsValid ?? false;
    }
}