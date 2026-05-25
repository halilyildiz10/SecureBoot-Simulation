using SecureStartLab.Enums;

namespace SecureStartLab.Models
{
    public class BootScenario
    {
        public string ScenarioId { get; set; } = Guid.NewGuid().ToString();
        public string ScenarioName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ComponentType? TargetComponent { get; set; }
        public string ExpectedResult { get; set; } = string.Empty;
        public int RiskModifier { get; set; }

        public void ApplyScenario(BootComponent component)
        {
            if (TargetComponent.HasValue && component.ComponentType == TargetComponent.Value)
            {
                component.CurrentHash = "TAMPERED_HASH_" + Guid.NewGuid().ToString("N").Substring(0, 16);
            }
        }

        public void ResetScenario() { }
    }
}