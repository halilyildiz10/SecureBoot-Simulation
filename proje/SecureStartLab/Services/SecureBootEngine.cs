using SecureStartLab.Models;
using SecureStartLab.Enums;
using SecureStartLab.Interfaces;

namespace SecureStartLab.Services
{
    public class SecureBootEngine
    {
        private readonly List<BootComponent> _components = new();
        private readonly LogManager _logManager;
        private readonly RiskAnalyzer _riskAnalyzer;
        private BootStatus _bootStatus = BootStatus.NotStarted;
        private int _riskScore = 0;
        private bool _isRunning = false;

        public IReadOnlyList<BootComponent> Components => _components.AsReadOnly();
        public BootStatus BootStatus => _bootStatus;
        public int RiskScore => _riskScore;
        public bool IsRunning => _isRunning;

        public event EventHandler<BootComponent>? ComponentVerified;
        public event EventHandler<BootStatus>? BootStatusChanged;

        public SecureBootEngine(LogManager logManager, RiskAnalyzer riskAnalyzer)
        {
            _logManager = logManager;
            _riskAnalyzer = riskAnalyzer;
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            _components.Add(new FirmwareComponent());
            _components.Add(new BootloaderComponent());
            _components.Add(new KernelComponent());
            _components.Add(new DriverComponent());
            _components.Add(new OperatingSystemComponent());
        }

        public async Task<bool> StartBootSimulationAsync()
        {
            if (_isRunning) return false;

            _isRunning = true;
            _bootStatus = BootStatus.Running;
            BootStatusChanged?.Invoke(this, _bootStatus);
            _logManager.AddInfo("Boot simulation started", "SecureBootEngine");

            _riskScore = 0;

            foreach (var component in _components)
            {
                if (_bootStatus == BootStatus.Blocked)
                {
                    _logManager.AddCritical($"Boot process blocked. {component.Name} verification skipped.", "SecureBootEngine");
                    break;
                }

                _logManager.AddInfo($"Verifying {component.Name}...", "SecureBootEngine");

                await Task.Delay(500);

                var status = component.Verify();
                component.VerificationStatus = status;

                switch (status)
                {
                    case VerificationStatus.Valid:
                        _logManager.AddSuccess($"{component.Name} verified successfully", component.Name);
                        break;
                    case VerificationStatus.HashMismatch:
                        _logManager.AddError($"{component.Name}: Hash mismatch detected!", component.Name);
                        _riskScore += 25;
                        break;
                    case VerificationStatus.MissingSignature:
                        _logManager.AddError($"{component.Name}: Missing digital signature!", component.Name);
                        _riskScore += 20;
                        break;
                    case VerificationStatus.RevokedCertificate:
                        _logManager.AddCritical($"{component.Name}: Certificate has been revoked!", component.Name);
                        _riskScore += 30;
                        break;
                    case VerificationStatus.UntrustedPublisher:
                        _logManager.AddWarning($"{component.Name}: Untrusted publisher detected!", component.Name);
                        _riskScore += 15;
                        break;
                    case VerificationStatus.Invalid:
                        _logManager.AddError($"{component.Name}: Verification failed!", component.Name);
                        _riskScore += 20;
                        break;
                    default:
                        _logManager.AddWarning($"{component.Name}: Verification status unknown", component.Name);
                        break;
                }

                ComponentVerified?.Invoke(this, component);

                if (component.IsCritical && status != VerificationStatus.Valid)
                {
                    _bootStatus = BootStatus.Blocked;
                    BootStatusChanged?.Invoke(this, _bootStatus);
                    _logManager.AddCritical($"CRITICAL: {component.Name} failed! Boot process stopped.", "SecureBootEngine");
                    break;
                }

                await Task.Delay(300);
            }

            if (_bootStatus != BootStatus.Blocked)
            {
                _bootStatus = BootStatus.Passed;
                BootStatusChanged?.Invoke(this, _bootStatus);
                _logManager.AddSuccess("Boot simulation completed successfully!", "SecureBootEngine");
            }

            _isRunning = false;
            _riskScore = Math.Min(_riskScore, 100);

            return _bootStatus == BootStatus.Passed;
        }

        public void StopBootProcess()
        {
            _bootStatus = BootStatus.Blocked;
            BootStatusChanged?.Invoke(this, _bootStatus);
            _logManager.AddCritical("Boot process manually stopped", "SecureBootEngine");
            _isRunning = false;
        }

        public void ResetSimulation()
        {
            _bootStatus = BootStatus.NotStarted;
            _riskScore = 0;
            _isRunning = false;

            foreach (var component in _components)
            {
                component.VerificationStatus = VerificationStatus.Unknown;
                component.RiskLevel = RiskLevel.Low;
            }

            _logManager.AddInfo("Simulation reset to initial state", "SecureBootEngine");
            BootStatusChanged?.Invoke(this, _bootStatus);
        }

        public BootComponent? GetComponentByType(ComponentType type)
        {
            return _components.FirstOrDefault(c => c.ComponentType == type);
        }

        public RiskLevel GetOverallRiskLevel()
        {
            return _riskAnalyzer.GetRiskLevel(_riskScore);
        }
    }
}