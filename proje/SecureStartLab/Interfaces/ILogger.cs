using SecureStartLab.Models;
using SecureStartLab.Enums;

namespace SecureStartLab.Interfaces
{
    public interface ILogger
    {
        void AddInfo(string message, string component);
        void AddWarning(string message, string component);
        void AddError(string message, string component);
        void AddSuccess(string message, string component);
        void AddCritical(string message, string component);
        List<LogEntry> GetAllLogs();
        void ClearLogs();
    }
}