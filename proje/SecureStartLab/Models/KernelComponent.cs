using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class KernelComponent : BootComponent
    {
        public string KernelMode { get; set; } = "Protected";
        public bool IsKernelProtected { get; set; } = true;

        public KernelComponent()
        {
            Name = "Windows NT Kernel";
            Version = "10.0.22631.388";
            ComponentType = ComponentType.Kernel;
            IsCritical = true;
            ExpectedHash = CalculateHashInternal("Windows_NT_Kernel_v10.0_Trusted");
            CurrentHash = ExpectedHash;
            Publisher = "Microsoft Corporation";
            Signature = new DigitalSignature
            {
                Publisher = "Microsoft Windows Kernel Signing CA",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(2)
            };
        }

        public override VerificationStatus Verify()
        {
            RiskLevel = RiskLevel.Low;

            if (!IsKernelProtected)
            {
                RiskLevel = RiskLevel.Critical;
                return VerificationStatus.Invalid;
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
                RiskLevel = RiskLevel.Critical;
                return sigStatus;
            }

            VerificationStatus = VerificationStatus.Valid;
            RiskLevel = RiskLevel.Low;
            return VerificationStatus;
        }

        public bool ValidateKernelIntegrity() => CheckIntegrity() && Signature?.IsValid == true;
        public bool CheckKernelModeSignature() => Signature?.Validate() == VerificationStatus.Valid;
    }
}