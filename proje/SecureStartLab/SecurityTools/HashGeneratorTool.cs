using System.Security.Cryptography;
using System.Text;

namespace SecureStartLab.SecurityTools
{
    public class HashGeneratorTool : SecurityTool
    {
        public override string ToolName => "Hash Generator";
        public override string Description => "Generate SHA-256 hash from text or simulate file hashing";

        public string GenerateHash(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                SetResult("Error: Input cannot be empty.");
                return LastResult;
            }

            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            var hashString = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();

            var result = $@"
╔═══════════════════════════════════════════════════════════╗
║                    HASH GENERATOR TOOL                    ║
╠═══════════════════════════════════════════════════════════╣
║ Input:     {input,-48} ║
║ Algorithm: SHA-256                                        ║
║ Hash:      {hashString,-48} ║
╚═══════════════════════════════════════════════════════════╝";

            SetResult(result);
            return result;
        }

        public override void Run()
        {
            GenerateHash("SecureStartLab_DefaultInput");
        }

        public string SimulateFileHash(string fileName)
        {
            var random = new Random();
            var fakeHash = string.Concat(Enumerable.Range(0, 64).Select(_ =>
                random.Next(16).ToString("x")));

            var result = $@"
╔═══════════════════════════════════════════════════════════╗
║               FILE HASH SIMULATION                        ║
╠═══════════════════════════════════════════════════════════╣
║ File:      {fileName,-48} ║
║ Algorithm: SHA-256                                        ║
║ Size:      {(random.Next(1000, 50000) * 1024).ToString(),-46} bytes ║
║ Hash:      {fakeHash,-48} ║
╚═══════════════════════════════════════════════════════════╝";

            SetResult(result);
            return result;
        }

        public static string GenerateForComparison(string original, string modified)
        {
            using var sha256 = SHA256.Create();
            var origBytes = Encoding.UTF8.GetBytes(original);
            var modBytes = Encoding.UTF8.GetBytes(modified);
            var origHash = BitConverter.ToString(sha256.ComputeHash(origBytes)).Replace("-", "").ToLowerInvariant();
            var modHash = BitConverter.ToString(sha256.ComputeHash(modBytes)).Replace("-", "").ToLowerInvariant();

            var match = string.Equals(origHash, modHash, StringComparison.OrdinalIgnoreCase);

            return $@"
Original Text:  {original}
Modified Text:  {modified}

Original Hash:  {origHash}
Modified Hash:  {modHash}

Status: {(match ? "MATCH (No change detected)" : "MISMATCH (Change detected!)")}
";
        }
    }
}