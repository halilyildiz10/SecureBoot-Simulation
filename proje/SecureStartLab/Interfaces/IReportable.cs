namespace SecureStartLab.Interfaces
{
    public interface IReportable
    {
        string GenerateReport();
        void ExportReport(string filePath);
    }
}