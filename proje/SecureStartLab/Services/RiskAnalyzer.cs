using SecureStartLab.Models;
using SecureStartLab.Enums;

namespace SecureStartLab.Services
{
    public class RiskAnalyzer
    {
        private readonly LogManager _logManager;

        public RiskAnalyzer(LogManager logManager)
        {
            _logManager = logManager;
        }

        public int CalculateComponentRisk(BootComponent component)
        {
            int risk = 0;

            switch (component.VerificationStatus)
            {
                case VerificationStatus.HashMismatch:
                    risk += 25;
                    break;
                case VerificationStatus.MissingSignature:
                    risk += 20;
                    break;
                case VerificationStatus.RevokedCertificate:
                    risk += 30;
                    break;
                case VerificationStatus.UntrustedPublisher:
                    risk += 15;
                    break;
                case VerificationStatus.Invalid:
                    risk += 20;
                    break;
                case VerificationStatus.Unknown:
                    risk += 10;
                    break;
            }

            if (component.IsCritical && risk > 0)
            {
                risk += 10;
            }

            return Math.Min(risk, 100);
        }

        public int CalculateTotalRisk(List<BootComponent> components)
        {
            int totalRisk = 0;

            foreach (var component in components)
            {
                component.RiskLevel = GetRiskLevel(CalculateComponentRisk(component));
                totalRisk += CalculateComponentRisk(component);
            }

            return Math.Min(totalRisk, 100);
        }

        public RiskLevel GetRiskLevel(int score)
        {
            return score switch
            {
                <= 30 => RiskLevel.Low,
                <= 60 => RiskLevel.Medium,
                <= 85 => RiskLevel.High,
                _ => RiskLevel.Critical
            };
        }

        public string GenerateRiskAdvice(RiskLevel level)
        {
            return level switch
            {
                RiskLevel.Low => "System integrity is acceptable. Continue normal operations.",
                RiskLevel.Medium => "Some security concerns detected. Monitor closely.",
                RiskLevel.High => "Significant security risks identified. Boot process should be reviewed.",
                RiskLevel.Critical => "CRITICAL: Boot process blocked. Immediate investigation required.",
                _ => "Unknown risk level."
            };
        }

        public RiskLevel CalculateOverallRisk(List<BootComponent> components)
        {
            int total = CalculateTotalRisk(components);
            return GetRiskLevel(total);
        }
    }
}