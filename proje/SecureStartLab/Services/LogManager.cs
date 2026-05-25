using SecureStartLab.Models;
using SecureStartLab.Enums;
using SecureStartLab.Interfaces;

namespace SecureStartLab.Services
{
    public class LogManager : ILogger
    {
        private readonly List<LogEntry> _logs = new();
        private readonly object _lock = new();

        public event EventHandler<LogEntry>? LogAdded;

        public void AddInfo(string message, string component)
        {
            AddLog(LogType.Info, message, component);
        }

        public void AddWarning(string message, string component)
        {
            AddLog(LogType.Warning, message, component);
        }

        public void AddError(string message, string component)
        {
            AddLog(LogType.Error, message, component);
        }

        public void AddSuccess(string message, string component)
        {
            AddLog(LogType.Success, message, component);
        }

        public void AddCritical(string message, string component)
        {
            AddLog(LogType.Critical, message, component);
        }

        private void AddLog(LogType type, string message, string component)
        {
            lock (_lock)
            {
                var entry = new LogEntry
                {
                    Time = DateTime.Now,
                    LogType = type,
                    Message = message,
                    RelatedComponent = component
                };
                _logs.Add(entry);
                LogAdded?.Invoke(this, entry);
            }
        }

        public List<LogEntry> GetAllLogs()
        {
            lock (_lock)
            {
                return new List<LogEntry>(_logs);
            }
        }

        public void ClearLogs()
        {
            lock (_lock)
            {
                _logs.Clear();
            }
        }

        public string GetLogSummary()
        {
            lock (_lock)
            {
                return $"Total: {_logs.Count} | " +
                       $"Success: {_logs.Count(l => l.LogType == LogType.Success)} | " +
                       $"Warning: {_logs.Count(l => l.LogType == LogType.Warning)} | " +
                       $"Error: {_logs.Count(l => l.LogType == LogType.Error)}";
            }
        }
    }
}