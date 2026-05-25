using SecureStartLab.Models;
using SecureStartLab.Enums;
using System.IO;
using System.Text.Json;

namespace SecureStartLab.Services
{
    public class ScenarioManager
    {
        private readonly List<BootScenario> _scenarios = new();
        private readonly LogManager _logManager;

        public ScenarioManager(LogManager logManager)
        {
            _logManager = logManager;
            LoadDefaultScenarios();
        }

        public List<BootScenario> GetAllScenarios() => new(_scenarios);

        private void LoadDefaultScenarios()
        {
            _scenarios.AddRange(new[]
            {
                new BootScenario
                {
                    ScenarioId = "SCN-001",
                    ScenarioName = "Normal Secure Boot",
                    Description = "All boot components are trusted and verified successfully.",
                    TargetComponent = null,
                    ExpectedResult = "Boot Passed",
                    RiskModifier = 0
                },
                new BootScenario
                {
                    ScenarioId = "SCN-002",
                    ScenarioName = "Tampered Kernel",
                    Description = "Kernel hash is changed and integrity verification fails.",
                    TargetComponent = ComponentType.Kernel,
                    ExpectedResult = "Boot Blocked",
                    RiskModifier = 35
                },
                new BootScenario
                {
                    ScenarioId = "SCN-003",
                    ScenarioName = "Unsigned Bootloader",
                    Description = "Bootloader does not have a valid digital signature.",
                    TargetComponent = ComponentType.Bootloader,
                    ExpectedResult = "Boot Blocked",
                    RiskModifier = 30
                },
                new BootScenario
                {
                    ScenarioId = "SCN-004",
                    ScenarioName = "Revoked Certificate",
                    Description = "A component's certificate has been revoked.",
                    TargetComponent = ComponentType.Driver,
                    ExpectedResult = "Boot Blocked",
                    RiskModifier = 30
                },
                new BootScenario
                {
                    ScenarioId = "SCN-005",
                    ScenarioName = "Unknown Driver",
                    Description = "A driver from an unknown publisher is detected.",
                    TargetComponent = ComponentType.Driver,
                    ExpectedResult = "Warning",
                    RiskModifier = 15
                },
                new BootScenario
                {
                    ScenarioId = "SCN-006",
                    ScenarioName = "Secure Boot Disabled",
                    Description = "Secure Boot is turned off in firmware settings.",
                    TargetComponent = ComponentType.Firmware,
                    ExpectedResult = "Boot Blocked",
                    RiskModifier = 40
                },
                new BootScenario
                {
                    ScenarioId = "SCN-007",
                    ScenarioName = "Hash Mismatch",
                    Description = "File hash does not match expected value.",
                    TargetComponent = ComponentType.Bootloader,
                    ExpectedResult = "Boot Blocked",
                    RiskModifier = 25
                },
                new BootScenario
                {
                    ScenarioId = "SCN-008",
                    ScenarioName = "Trusted Boot",
                    Description = "All components verified with trusted certificates.",
                    TargetComponent = null,
                    ExpectedResult = "Boot Passed",
                    RiskModifier = 0
                }
            });
        }

        public BootScenario? GetScenarioByName(string name)
        {
            return _scenarios.FirstOrDefault(s =>
                s.ScenarioName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public BootScenario? GetScenarioById(string id)
        {
            return _scenarios.FirstOrDefault(s => s.ScenarioId == id);
        }

        public void ApplyScenario(BootScenario scenario, List<BootComponent> components)
        {
            _logManager.AddInfo($"Applying scenario: {scenario.ScenarioName}", "ScenarioManager");

            foreach (var component in components)
            {
                if (scenario.TargetComponent.HasValue &&
                    component.ComponentType == scenario.TargetComponent.Value)
                {
                    switch (scenario.ScenarioName)
                    {
                        case "Tampered Kernel":
                            component.CurrentHash = "TAMPERED_" + Guid.NewGuid().ToString("N").Substring(0, 20);
                            break;
                        case "Unsigned Bootloader":
                            component.Signature = null;
                            break;
                        case "Revoked Certificate":
                            if (component.Signature != null)
                            {
                                component.Signature.IsRevoked = true;
                                component.Signature.IsValid = false;
                            }
                            break;
                        case "Unknown Driver":
                            component.Publisher = "Unknown Vendor";
                            if (component.Signature != null)
                            {
                                component.Signature.Publisher = "Unknown Vendor";
                            }
                            break;
                        case "Secure Boot Disabled":
                            if (component is FirmwareComponent firmware)
                            {
                                firmware.IsSecureBootEnabled = false;
                            }
                            break;
                        case "Hash Mismatch":
                            component.CurrentHash = "MISMATCH_" + Guid.NewGuid().ToString("N").Substring(0, 20);
                            break;
                    }
                }
            }

            _logManager.AddSuccess($"Scenario '{scenario.ScenarioName}' applied successfully", "ScenarioManager");
        }

        public void ResetComponents(List<BootComponent> components)
        {
            foreach (var component in components)
            {
                component.VerificationStatus = VerificationStatus.Unknown;
                component.RiskLevel = RiskLevel.Low;
            }
            _logManager.AddInfo("All components reset to default state", "ScenarioManager");
        }

        public async Task SaveScenariosToJsonAsync(string filePath)
        {
            var json = JsonSerializer.Serialize(_scenarios, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            await File.WriteAllTextAsync(filePath, json);
        }
    }
}