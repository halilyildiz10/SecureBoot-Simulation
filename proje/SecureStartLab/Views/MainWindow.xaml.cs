using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Linq;
using SecureStartLab.Services;
using SecureStartLab.Models;
using SecureStartLab.Enums;
using SecureStartLab.SecurityTools;

namespace SecureStartLab
{
    public partial class MainWindow : Window
    {
        private readonly LogManager _logManager;
        private readonly RiskAnalyzer _riskAnalyzer;
        private readonly SecureBootEngine _bootEngine;
        private readonly ScenarioManager _scenarioManager;
        private readonly ReportGenerator _reportGenerator;
        private readonly HashService _hashService;

        private BootScenario? _currentScenario;
        private string _currentView = "Dashboard";

        // Navigation button references for active state styling
        private Button[] _navButtons = Array.Empty<Button>();

        public MainWindow()
        {
            InitializeComponent();

            _logManager = new LogManager();
            _riskAnalyzer = new RiskAnalyzer(_logManager);
            _bootEngine = new SecureBootEngine(_logManager, _riskAnalyzer);
            _scenarioManager = new ScenarioManager(_logManager);
            _reportGenerator = new ReportGenerator(_logManager, _riskAnalyzer);
            _hashService = new HashService();

            _bootEngine.ComponentVerified += OnComponentVerified;
            _bootEngine.BootStatusChanged += OnBootStatusChanged;
            _logManager.LogAdded += OnLogAdded;

            // Initialize navigation button array
            _navButtons = new[] { btnDashboard, btnSimulation, btnScenarios, btnLogs, btnReports, btnAbout };

            // Load scenarios into the list
            LoadScenarios();

            // Load logs
            LoadLogs();

            UpdateDashboard();
            UpdateNavButtonStyles();
        }

        private void LoadScenarios()
        {
            var scenarios = _scenarioManager.GetAllScenarios();
            scenarioListBox.ItemsSource = scenarios;
        }

        private void LoadLogs()
        {
            var logs = _logManager.GetAllLogs();
            logListBox.ItemsSource = logs;
            UpdateLogStats(logs);
        }

        private void UpdateLogStats(System.Collections.Generic.List<LogEntry> logs)
        {
            txtTotalLogs.Text = logs.Count.ToString();
            txtInfoLogs.Text = logs.Count(l => l.LogType == SecureStartLab.Enums.LogType.Info).ToString();
            txtWarningLogs.Text = logs.Count(l => l.LogType == SecureStartLab.Enums.LogType.Warning).ToString();
            txtErrorLogs.Text = logs.Count(l => l.LogType == SecureStartLab.Enums.LogType.Error).ToString();
        }

        private void UpdateNavButtonStyles()
        {
            foreach (var btn in _navButtons)
            {
                // Reset all buttons to default style
                btn.Style = (Style)FindResource("NavButton");
            }

            // Set active button style based on current view
            switch (_currentView)
            {
                case "Dashboard":
                    btnDashboard.Style = (Style)FindResource("NavButtonActive");
                    break;
                case "Simulation":
                    btnSimulation.Style = (Style)FindResource("NavButtonActive");
                    break;
                case "Scenarios":
                    btnScenarios.Style = (Style)FindResource("NavButtonActive");
                    break;
                case "Logs":
                    btnLogs.Style = (Style)FindResource("NavButtonActive");
                    break;
                case "Reports":
                    btnReports.Style = (Style)FindResource("NavButtonActive");
                    break;
            }
        }

        private void ShowPanel(string panelName)
        {
            // Hide all panels
            dashboardPanel.Visibility = Visibility.Collapsed;
            simulationPanel.Visibility = Visibility.Collapsed;
            scenarioPanel.Visibility = Visibility.Collapsed;
            logsPanel.Visibility = Visibility.Collapsed;
            reportsPanel.Visibility = Visibility.Collapsed;

            // Show the selected panel
            switch (panelName)
            {
                case "Dashboard":
                    dashboardPanel.Visibility = Visibility.Visible;
                    _currentView = "Dashboard";
                    break;
                case "Simulation":
                    simulationPanel.Visibility = Visibility.Visible;
                    UpdateSimulationPanel();
                    _currentView = "Simulation";
                    break;
                case "Scenarios":
                    scenarioPanel.Visibility = Visibility.Visible;
                    LoadScenarios();
                    _currentView = "Scenarios";
                    break;
                case "Logs":
                    logsPanel.Visibility = Visibility.Visible;
                    LoadLogs();
                    _currentView = "Logs";
                    break;
                case "Reports":
                    reportsPanel.Visibility = Visibility.Visible;
                    _currentView = "Reports";
                    break;
            }

            UpdateNavButtonStyles();
        }

        private void UpdateSimulationPanel()
        {
            if (_currentScenario != null)
            {
                txtSimSelectedScenario.Text = $"{_currentScenario.ScenarioName} - {_currentScenario.Description}";
            }
            else
            {
                txtSimSelectedScenario.Text = "No scenario selected - go to Scenarios to select one";
            }
        }

        private void OnComponentVerified(object? sender, BootComponent component)
        {
            Dispatcher.Invoke(() => UpdateComponentIndicator(component));
        }

        private void OnBootStatusChanged(object? sender, BootStatus status)
        {
            Dispatcher.Invoke(() => {
                txtLastBootResult.Text = status.ToString();
                txtLastBootResult.Foreground = status switch
                {
                    BootStatus.Passed => new SolidColorBrush(Color.FromRgb(16, 185, 129)),
                    BootStatus.Blocked => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                    BootStatus.Failed => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                    _ => new SolidColorBrush(Color.FromRgb(148, 163, 184))
                };

                // Update simulation panel result
                txtSimResult.Text = $"Status: {status}\nRisk Score: {_bootEngine.RiskScore}/100\nRisk Level: {_bootEngine.GetOverallRiskLevel()}";
            });
        }

        private void OnLogAdded(object? sender, LogEntry entry)
        {
            Dispatcher.Invoke(() => {
                if (_currentView == "Logs")
                {
                    LoadLogs();
                }
            });
        }

        private void UpdateComponentIndicator(BootComponent component)
        {
            var brush = component.VerificationStatus switch
            {
                VerificationStatus.Valid => new SolidColorBrush(Color.FromRgb(16, 185, 129)),
                VerificationStatus.Invalid => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                VerificationStatus.HashMismatch => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                VerificationStatus.MissingSignature => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                VerificationStatus.RevokedCertificate => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                VerificationStatus.UntrustedPublisher => new SolidColorBrush(Color.FromRgb(245, 158, 11)),
                _ => new SolidColorBrush(Color.FromRgb(55, 65, 81))
            };

            Button? indicator = component.ComponentType switch
            {
                ComponentType.Firmware => fwIndicator,
                ComponentType.Bootloader => blIndicator,
                ComponentType.Kernel => krIndicator,
                ComponentType.Driver => drIndicator,
                ComponentType.OperatingSystem => osIndicator,
                _ => null
            };

            TextBlock? statusText = component.ComponentType switch
            {
                ComponentType.Firmware => fwStatus,
                ComponentType.Bootloader => blStatus,
                ComponentType.Kernel => krStatus,
                ComponentType.Driver => drStatus,
                ComponentType.OperatingSystem => osStatus,
                _ => null
            };

            if (indicator != null)
            {
                indicator.Background = brush;
            }

            if (statusText != null)
            {
                statusText.Text = component.VerificationStatus.ToString();
                statusText.Foreground = new SolidColorBrush(Colors.White);
            }
        }

        private void UpdateDashboard()
        {
            var riskLevel = _bootEngine.GetOverallRiskLevel();
            txtRiskScore.Text = $"{_bootEngine.RiskScore}";
            txtRiskScore.Foreground = riskLevel switch
            {
                RiskLevel.Low => new SolidColorBrush(Color.FromRgb(16, 185, 129)),
                RiskLevel.Medium => new SolidColorBrush(Color.FromRgb(245, 158, 11)),
                RiskLevel.High => new SolidColorBrush(Color.FromRgb(249, 115, 22)),
                RiskLevel.Critical => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
                _ => new SolidColorBrush(Color.FromRgb(34, 211, 238))
            };

            if (_currentScenario != null)
            {
                txtActiveScenario.Text = _currentScenario.ScenarioName;
                txtActiveScenario.Foreground = new SolidColorBrush(Color.FromRgb(167, 139, 250));
            }
        }

        private void NavigateToDashboard(object sender, RoutedEventArgs e)
        {
            ShowPanel("Dashboard");
        }

        private void NavigateToSimulation(object sender, RoutedEventArgs e)
        {
            ShowPanel("Simulation");
        }

        private void NavigateToScenarios(object sender, RoutedEventArgs e)
        {
            ShowPanel("Scenarios");
        }

        private void NavigateToLogs(object sender, RoutedEventArgs e)
        {
            ShowPanel("Logs");
        }

        private void NavigateToReports(object sender, RoutedEventArgs e)
        {
            ShowPanel("Reports");
        }

        private void NavigateToAbout(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "SecureStart Lab v1.0\n\n" +
                "Secure Boot Simulation / Security Tools\n\n" +
                "An educational OOP project demonstrating:\n" +
                "- Secure Boot chain verification\n" +
                "- Hash and signature validation\n" +
                "- Risk assessment\n\n" +
                "For educational purposes only.\n" +
                "Does not modify real system settings.",
                "About SecureStart Lab",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void ScenarioListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (scenarioListBox.SelectedItem is BootScenario scenario)
            {
                btnSelectScenario.IsEnabled = true;
                txtScenarioDetails.Text = $"Scenario: {scenario.ScenarioName}\n\nDescription:\n{scenario.Description}\n\nTarget Component: {scenario.TargetComponent}\nRisk Modifier: {scenario.RiskModifier}%";

                selectedScenarioInfo.Visibility = Visibility.Visible;
                txtSelectedScenarioName.Text = scenario.ScenarioName;
                txtExpectedResult.Text = scenario.ExpectedResult;
            }
            else
            {
                btnSelectScenario.IsEnabled = false;
                txtScenarioDetails.Text = "Select a scenario to view details";
                selectedScenarioInfo.Visibility = Visibility.Collapsed;
            }
        }

        private void ScenarioListBox_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (scenarioListBox.SelectedItem is BootScenario scenario)
            {
                _currentScenario = scenario;
                txtActiveScenario.Text = scenario.ScenarioName;
                txtActiveScenario.Foreground = new SolidColorBrush(Color.FromRgb(167, 139, 250));

                MessageBox.Show($"Scenario '{scenario.ScenarioName}' selected!\n\nGo to Simulation to run the boot simulation with this scenario.",
                    "Scenario Selected", MessageBoxButton.OK, MessageBoxImage.Information);

                ShowPanel("Simulation");
            }
        }

        private void SelectScenario_Click(object sender, RoutedEventArgs e)
        {
            if (scenarioListBox.SelectedItem is BootScenario scenario)
            {
                _currentScenario = scenario;
                txtActiveScenario.Text = scenario.ScenarioName;
                txtActiveScenario.Foreground = new SolidColorBrush(Color.FromRgb(167, 139, 250));

                MessageBox.Show($"Scenario '{scenario.ScenarioName}' selected!\n\nGo to Simulation to run the boot simulation with this scenario.",
                    "Scenario Selected", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void StartSimulation_Click(object sender, RoutedEventArgs e)
        {
            if (_currentScenario != null)
            {
                _scenarioManager.ApplyScenario(_currentScenario, _bootEngine.Components.ToList());
            }

            await _bootEngine.StartBootSimulationAsync();
            UpdateDashboard();

            // Update simulation panel as well
            if (_currentScenario != null)
            {
                txtSimSelectedScenario.Text = $"{_currentScenario.ScenarioName} - {_currentScenario.Description}";
            }
        }

        private void ResetSimulation_Click(object sender, RoutedEventArgs e)
        {
            _bootEngine.ResetSimulation();
            _currentScenario = null;

            var grayBrush = new SolidColorBrush(Color.FromRgb(55, 65, 81));
            fwIndicator.Background = grayBrush;
            blIndicator.Background = grayBrush;
            krIndicator.Background = grayBrush;
            drIndicator.Background = grayBrush;
            osIndicator.Background = grayBrush;

            fwStatus.Text = "--";
            blStatus.Text = "--";
            krStatus.Text = "--";
            drStatus.Text = "--";
            osStatus.Text = "--";

            txtLastBootResult.Text = "Not Run";
            txtLastBootResult.Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184));
            txtRiskScore.Text = "--";
            txtActiveScenario.Text = "None";
            txtActiveScenario.Foreground = new SolidColorBrush(Color.FromRgb(167, 139, 250));

            UpdateDashboard();
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            var report = _reportGenerator.GenerateReport();
            txtReportContent.Text = report;
        }

        private void RefreshDashboard_Click(object sender, RoutedEventArgs e)
        {
            UpdateDashboard();
            LoadLogs();
            MessageBox.Show("Dashboard refreshed!", "Refresh", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BootComponent_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                var componentType = button.Name switch
                {
                    "fwIndicator" => ComponentType.Firmware,
                    "blIndicator" => ComponentType.Bootloader,
                    "krIndicator" => ComponentType.Kernel,
                    "drIndicator" => ComponentType.Driver,
                    "osIndicator" => ComponentType.OperatingSystem,
                    "simFwIndicator" => ComponentType.Firmware,
                    "simBlIndicator" => ComponentType.Bootloader,
                    "simKrIndicator" => ComponentType.Kernel,
                    "simDrIndicator" => ComponentType.Driver,
                    "simOsIndicator" => ComponentType.OperatingSystem,
                    _ => (ComponentType?)null
                };

                if (componentType.HasValue)
                {
                    var component = _bootEngine.Components.FirstOrDefault(c => c.ComponentType == componentType.Value);

                    if (component != null)
                    {
                        ShowComponentDetails(component);
                    }
                }
            }
        }

        private void ShowComponentDetails(BootComponent component)
        {
            var statusColor = component.VerificationStatus switch
            {
                VerificationStatus.Valid => "#10B981",
                VerificationStatus.Invalid => "#EF4444",
                VerificationStatus.HashMismatch => "#EF4444",
                VerificationStatus.MissingSignature => "#EF4444",
                VerificationStatus.RevokedCertificate => "#EF4444",
                VerificationStatus.UntrustedPublisher => "#F59E0B",
                _ => "#94A3B8"
            };

            txtComponentTitle.Text = $"{component.ComponentType} Details";
            txtComponentInfo.Text = $"Type: {component.ComponentType}\n" +
                                   $"Status: {component.VerificationStatus}\n" +
                                   $"Hash: {component.CurrentHash?.Substring(0, Math.Min(16, component.CurrentHash?.Length ?? 0))}...\n" +
                                   $"Publisher: {component.Publisher}\n" +
                                   $"Is Signed: {component.Signature != null}";

            overlay.Visibility = Visibility.Visible;
            componentDetailsPopup.Visibility = Visibility.Visible;
        }

        private void CloseComponentDetails_Click(object sender, RoutedEventArgs e)
        {
            componentDetailsPopup.Visibility = Visibility.Collapsed;
            overlay.Visibility = Visibility.Collapsed;
        }

        private void Overlay_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            componentDetailsPopup.Visibility = Visibility.Collapsed;
            overlay.Visibility = Visibility.Collapsed;
        }
    }
}