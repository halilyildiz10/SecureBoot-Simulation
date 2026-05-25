using SecureStartLab.Models;
using SecureStartLab.Enums;
using SecureStartLab.Interfaces;
using System.IO;

namespace SecureStartLab.Services
{
    public class ReportGenerator : IReportable
    {
        private readonly LogManager _logManager;
        private readonly RiskAnalyzer _riskAnalyzer;

        public ReportGenerator(LogManager logManager, RiskAnalyzer riskAnalyzer)
        {
            _logManager = logManager;
            _riskAnalyzer = riskAnalyzer;
        }

        public string GenerateReport()
        {
            var logs = _logManager.GetAllLogs();
            var sb = new System.Text.StringBuilder();

            sb.AppendLine("=================================================================");
            sb.AppendLine("             SECURESTART LAB - BOOT SECURITY REPORT");
            sb.AppendLine("=================================================================");
            sb.AppendLine();
            sb.AppendLine($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();

            var bootResult = logs.Any(l => l.LogType == LogType.Error || l.LogType == LogType.Critical)
                ? "BLOCKED" : "PASSED";
            sb.AppendLine($"Boot Result: {bootResult}");

            var riskLogs = logs.Where(l => l.LogType == LogType.Error || l.LogType == LogType.Critical).ToList();
            var riskScore = Math.Min(riskLogs.Count * 15, 100);
            var riskLevel = _riskAnalyzer.GetRiskLevel(riskScore);

            sb.AppendLine($"Risk Score: {riskScore}/100");
            sb.AppendLine($"Risk Level: {riskLevel}");
            sb.AppendLine();

            sb.AppendLine("-----------------------------------------------------------------");
            sb.AppendLine("                      LOG ENTRIES");
            sb.AppendLine("-----------------------------------------------------------------");

            foreach (var log in logs)
            {
                var icon = log.LogType switch
                {
                    LogType.Success => "[OK]",
                    LogType.Error => "[ERR]",
                    LogType.Warning => "[WARN]",
                    LogType.Critical => "[CRIT]",
                    _ => "[INFO]"
                };
                sb.AppendLine($"{icon} [{log.Time:HH:mm:ss}] {log.RelatedComponent}: {log.Message}");
            }

            sb.AppendLine();
            sb.AppendLine("-----------------------------------------------------------------");
            sb.AppendLine("                      RECOMMENDATION");
            sb.AppendLine("-----------------------------------------------------------------");
            sb.AppendLine(_riskAnalyzer.GenerateRiskAdvice(riskLevel));
            sb.AppendLine();
            sb.AppendLine("=================================================================");

            return sb.ToString();
        }

        public string GenerateJsonReport()
        {
            var logs = _logManager.GetAllLogs();
            var riskLogs = logs.Where(l => l.LogType == LogType.Error || l.LogType == LogType.Critical).ToList();
            var riskScore = Math.Min(riskLogs.Count * 15, 100);

            var report = new
            {
                GeneratedAt = DateTime.Now,
                BootResult = logs.Any(l => l.LogType == LogType.Error || l.LogType == LogType.Critical)
                    ? "BLOCKED" : "PASSED",
                RiskScore = riskScore,
                RiskLevel = _riskAnalyzer.GetRiskLevel(riskScore).ToString(),
                TotalLogs = logs.Count,
                Logs = logs.Select(l => new
                {
                    l.Time,
                    l.LogType,
                    l.Message,
                    l.RelatedComponent
                }),
                Recommendation = _riskAnalyzer.GenerateRiskAdvice(_riskAnalyzer.GetRiskLevel(riskScore))
            };

            return System.Text.Json.JsonSerializer.Serialize(report, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        public void ExportReport(string filePath)
        {
            var content = GenerateReport();
            File.WriteAllText(filePath, content);
        }
    }
}