namespace SecureStartLab.Models
{
    public class HashResult
    {
        public string Algorithm { get; set; } = "SHA-256";
        public string OriginalValue { get; set; } = string.Empty;
        public string CalculatedHash { get; set; } = string.Empty;
        public string ExpectedHash { get; set; } = string.Empty;
        public bool IsMatch { get; set; }

        public bool Compare()
        {
            IsMatch = string.Equals(CalculatedHash, ExpectedHash, StringComparison.OrdinalIgnoreCase);
            return IsMatch;
        }

        public string GetResultMessage()
        {
            return IsMatch ? "Hash match successful" : "Hash mismatch detected";
        }
    }
}