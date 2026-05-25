namespace SecureStartLab.Interfaces
{
    public interface IVerifiable
    {
        bool Verify();
        string GetVerificationResult();
    }
}