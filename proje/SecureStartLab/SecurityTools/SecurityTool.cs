using SecureStartLab.Interfaces;

namespace SecureStartLab.SecurityTools
{
    public abstract class SecurityTool : ISecurityTool
    {
        public abstract string ToolName { get; }
        public abstract string Description { get; }
        public string LastResult { get; protected set; } = string.Empty;

        public abstract void Run();

        public virtual string GetResult()
        {
            return LastResult;
        }

        protected void SetResult(string result)
        {
            LastResult = result;
        }
    }
}