using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class LogEntry
    {
        public DateTime Time { get; set; } = DateTime.Now;
        public LogType LogType { get; set; }
        public string Message { get; set; } = string.Empty;
        public string RelatedComponent { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"[{Time:HH:mm:ss}] [{LogType}] {RelatedComponent}: {Message}";
        }
    }
}