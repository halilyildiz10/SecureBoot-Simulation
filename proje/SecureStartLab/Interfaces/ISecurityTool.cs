namespace SecureStartLab.Interfaces
{
    public interface ISecurityTool
    {
        string ToolName { get; }
        string Description { get; }
        string LastResult { get; }
        void Run();
        string GetResult();
    }
}