using System.Text.RegularExpressions;

namespace SecureStartLab.SecurityTools
{
    public class PasswordAnalyzerTool : SecurityTool
    {
        public override string ToolName => "Password Strength Analyzer";
        public override string Description => "Analyze password strength based on security criteria";

        public string AnalyzePassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                SetResult("Error: Password cannot be empty.");
                return LastResult;
            }

            int score = 0;
            var feedback = new List<string>();

            if (password.Length >= 8) score += 10;
            else feedback.Add("Should be at least 8 characters");

            if (password.Length >= 12) score += 10;

            if (Regex.IsMatch(password, @"[A-Z]")) score += 15;
            else feedback.Add("Missing uppercase letters");

            if (Regex.IsMatch(password, @"[a-z]")) score += 15;
            else feedback.Add("Missing lowercase letters");

            if (Regex.IsMatch(password, @"[0-9]")) score += 15;
            else feedback.Add("Missing numbers");

            if (Regex.IsMatch(password, @"[!@#$%^&*(),.?\:{ }|<>]")) score += 20;
            else feedback.Add("Missing special characters");

            if (!Regex.IsMatch(password, @"(.)\1{2,}"))
            {
                score += 10;
            }
            else
            {
                feedback.Add("Contains repeated characters");
            }

            var commonPatterns = new[] { "password", "123456", "qwerty", "admin" };
            if (!commonPatterns.Any(p => password.ToLower().Contains(p)))
            {
                score += 5;
            }
            else
            {
                feedback.Add("Contains common pattern");
            }

            score = Math.Min(score, 100);

            var strength = score switch
            {
                <= 25 => "WEAK",
                <= 50 => "MEDIUM",
                <= 75 => "STRONG",
                _ => "VERY STRONG"
            };

            var strengthIcon = strength switch
            {
                "WEAK" => "WARNING",
                "MEDIUM" => "MEDIUM",
                "STRONG" => "OK",
                "VERY STRONG" => "BEST",
                _ => "UNKNOWN"
            };

            var hasUpper = Regex.IsMatch(password, @"[A-Z]");
            var hasLower = Regex.IsMatch(password, @"[a-z]");
            var hasNum = Regex.IsMatch(password, @"[0-9]");
            var hasSpecial = Regex.IsMatch(password, @"[!@#$%^&*(),.?\:{ }|<>]");

            var result = $@"
╔═══════════════════════════════════════════════════════════╗
║            PASSWORD STRENGTH ANALYZER                     ║
╠═══════════════════════════════════════════════════════════╣
║ Password:  {new string('*', password.Length),-48}║
║ Length:    {password.Length} characters                       ║
║                                                   ║
║ Score:     {score}/100                                       ║
║ Strength:  [{strengthIcon}] {strength,-40}         ║
║                                                   ║
║ Character Analysis:                                ║
║   - Uppercase:    {(hasUpper ? "YES" : "NO"),-48}          ║
║   - Lowercase:    {(hasLower ? "YES" : "NO"),-48}          ║
║   - Numbers:      {(hasNum ? "YES" : "NO"),-48}          ║
║   - Special:      {(hasSpecial ? "YES" : "NO"),-48}          ║
╚═══════════════════════════════════════════════════════════╝";

            if (feedback.Count > 0)
            {
                result += "\nRecommendations:\n" + string.Join("\n", feedback.Select(f => $"  - {f}"));
            }

            SetResult(result);
            return result;
        }

        public override void Run()
        {
            AnalyzePassword("SamplePassword123!");
        }

        public int CalculatePasswordScore(string password)
        {
            if (string.IsNullOrEmpty(password)) return 0;

            int score = 0;
            if (password.Length >= 8) score += 10;
            if (password.Length >= 12) score += 10;
            if (Regex.IsMatch(password, @"[A-Z]")) score += 15;
            if (Regex.IsMatch(password, @"[a-z]")) score += 15;
            if (Regex.IsMatch(password, @"[0-9]")) score += 15;
            if (Regex.IsMatch(password, @"[!@#$%^&*(),.?\:{ }|<>]")) score += 20;
            if (!Regex.IsMatch(password, @"(.)\1{2,}")) score += 10;

            return Math.Min(score, 100);
        }
    }
}