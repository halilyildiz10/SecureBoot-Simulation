using SecureStartLab.Models;
using SecureStartLab.Enums;

namespace SecureStartLab.SecurityTools
{
    public class SignatureVerifierTool : SecurityTool
    {
        public override string ToolName => "Signature Verifier";
        public override string Description => "Verify digital signatures and certificate status";

        public string VerifySignature(DigitalSignature? signature, string publisher)
        {
            string output;

            if (signature == null)
            {
                output = $@"
╔═══════════════════════════════════════════════════════════╗
║               SIGNATURE VERIFIER TOOL                     ║
╠═══════════════════════════════════════════════════════════╣
║ Publisher: {publisher,-48} ║
║ Status:    MISSING SIGNATURE                              ║
║ Risk:      HIGH - No cryptographic proof of authenticity  ║
╚═══════════════════════════════════════════════════════════╝";
                SetResult(output);
                return output;
            }

            var status = signature.Validate();
            var riskLevel = status switch
            {
                VerificationStatus.Valid => "LOW",
                VerificationStatus.RevokedCertificate => "CRITICAL",
                VerificationStatus.Invalid => "HIGH",
                VerificationStatus.UntrustedPublisher => "MEDIUM",
                _ => "UNKNOWN"
            };

            output = $@"
╔═══════════════════════════════════════════════════════════╗
║               SIGNATURE VERIFIER TOOL                     ║
╠═══════════════════════════════════════════════════════════╣
║ Publisher:       {signature.Publisher,-40} ║
║ Issuer:          {signature.Issuer,-40} ║
║ Created:         {signature.CreatedDate:yyyy-MM-dd,-40} ║
║ Expires:         {signature.ExpirationDate:yyyy-MM-dd,-40} ║
║ Status:          {signature.GetSignatureStatus(),-48} ║
║ Is Valid:        {(signature.IsValid ? "Yes" : "No"),-48} ║
║ Is Revoked:      {(signature.IsRevoked ? "Yes" : "No"),-48} ║
║ Is Expired:      {(signature.IsExpired ? "Yes" : "No"),-48} ║
║ Risk Level:      {riskLevel,-48} ║
╚═══════════════════════════════════════════════════════════╝";

            SetResult(output);
            return output;
        }

        public override void Run()
        {
            var demoSig = new DigitalSignature
            {
                Publisher = "Demo Publisher",
                Issuer = "Demo CA",
                IsValid = true,
                ExpirationDate = DateTime.Now.AddYears(1)
            };
            VerifySignature(demoSig, demoSig.Publisher);
        }

        public string SimulateSignatureVerification(string fileName, bool isSigned, bool isValid, bool isRevoked = false)
        {
            string status, risk;

            if (!isSigned)
            {
                status = "MISSING SIGNATURE";
                risk = "HIGH";
            }
            else if (isRevoked)
            {
                status = "REVOKED CERTIFICATE";
                risk = "CRITICAL";
            }
            else if (!isValid)
            {
                status = "INVALID SIGNATURE";
                risk = "HIGH";
            }
            else
            {
                status = "VALID SIGNATURE";
                risk = "LOW";
            }

            var output = $@"
╔═══════════════════════════════════════════════════════════╗
║               SIGNATURE VERIFICATION                      ║
╠═══════════════════════════════════════════════════════════╣
║ File:      {fileName,-48} ║
║ Signed:    {(isSigned ? "Yes" : "No"),-48} ║
║ Status:    {status,-48} ║
║ Risk:      {risk,-48} ║
╚═══════════════════════════════════════════════════════════╝";

            SetResult(output);
            return output;
        }
    }
}