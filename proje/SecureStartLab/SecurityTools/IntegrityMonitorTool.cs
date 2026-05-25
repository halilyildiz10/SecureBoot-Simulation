using SecureStartLab.Models;
using SecureStartLab.Enums;

namespace SecureStartLab.SecurityTools
{
    public class IntegrityMonitorTool : SecurityTool
    {
        public override string ToolName => "File Integrity Monitor";
        public override string Description => "Simulate file integrity monitoring and change detection";

        private readonly Dictionary<string, string> _fileHashes = new();
        private readonly Random _random = new();

        public string SimulateFileState(string fileName, bool isChanged, bool isCorrupted = false)
        {
            string hash;
            string status;
            string risk;

            if (!_fileHashes.ContainsKey(fileName))
            {
                hash = GenerateFakeHash();
                _fileHashes[fileName] = hash;
            }
            else
            {
                hash = _fileHashes[fileName];
            }

            if (isCorrupted)
            {
                status = "FILE CORRUPTED";
                risk = "CRITICAL";
            }
            else if (isChanged)
            {
                var newHash = GenerateFakeHash();
                _fileHashes[fileName] = newHash;
                hash = newHash;
                status = "HASH MISMATCH - FILE MODIFIED";
                risk = "HIGH";
            }
            else
            {
                status = "INTEGRITY VERIFIED";
                risk = "LOW";
            }

            var result = $@"
╔═══════════════════════════════════════════════════════════╗
║            FILE INTEGRITY MONITOR                        ║
╠═══════════════════════════════════════════════════════════╣
║ File:      {fileName,-48} ║
║ Stored Hash: {hash,-47} ║
║ Status:     {status,-47} ║
║ Risk Level: {risk,-47} ║
╚═══════════════════════════════════════════════════════════╝";

            SetResult(result);
            return result;
        }

        public override void Run()
        {
            SimulateFileState("bootmgr.dll", false);
        }

        private string GenerateFakeHash()
        {
            return string.Concat(Enumerable.Range(0, 64).Select(_ =>
                _random.Next(16).ToString("x")));
        }

        public string MonitorDirectory(string directoryPath)
        {
            var files = new[] { "ntoskrnl.exe", "hal.dll", "winload.efi", "bootmgfw.efi" };
            var results = new List<string>();

            results.Add($@"
╔═══════════════════════════════════════════════════════════╗
║            DIRECTORY INTEGRITY SCAN                       ║
╠═══════════════════════════════════════════════════════════╣
║ Directory: {directoryPath,-48} ║
║ Files Scanned: {files.Length,-46} ║
╠═══════════════════════════════════════════════════════════╣");

            foreach (var file in files)
            {
                var isChanged = _random.Next(100) < 20;
                var result = SimulateFileState(file, isChanged);
                results.Add(result);
            }

            return string.Join("\n", results);
        }

        public List<FileIntegrityResult> CheckMultipleFiles(List<string> fileNames)
        {
            var results = new List<FileIntegrityResult>();

            foreach (var file in fileNames)
            {
                var isChanged = _random.Next(100) < 15;
                var isCorrupted = _random.Next(100) < 5;

                results.Add(new FileIntegrityResult
                {
                    FileName = file,
                    IsModified = isChanged,
                    IsCorrupted = isCorrupted,
                    Status = isCorrupted ? "CORRUPTED" : (isChanged ? "MODIFIED" : "INTACT"),
                    RiskLevel = isCorrupted ? RiskLevel.Critical : (isChanged ? RiskLevel.High : RiskLevel.Low)
                });
            }

            return results;
        }
    }

    public class FileIntegrityResult
    {
        public string FileName { get; set; } = string.Empty;
        public bool IsModified { get; set; }
        public bool IsCorrupted { get; set; }
        public string Status { get; set; } = string.Empty;
        public RiskLevel RiskLevel { get; set; }
    }
}