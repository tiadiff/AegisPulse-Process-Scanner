using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using AegisPulse.Models;

namespace AegisPulse;

public partial class MainWindow : Window
{
    private readonly ProcessScanner _scanner;
    private readonly LocalCacheManager _cacheManager;

    public ObservableCollection<ProcessReportViewModel> ProcessReports { get; set; } = new();

    public MainWindow()
    {
        InitializeComponent();
        ProcessGrid.ItemsSource = ProcessReports;

        _cacheManager = new LocalCacheManager();
        _cacheManager.LoadCache();
        _scanner = new ProcessScanner(_cacheManager);
    }

    private async void ScanButton_Click(object sender, RoutedEventArgs e)
    {
        // UI Loading state
        ScanButton.IsEnabled = false;
        BtnText.Text = "Scansione in corso...";
        BtnIcon.Text = "⏳ ";
        ProcessReports.Clear();
        
        TxtTotal.Text = "0";
        TxtSafe.Text = "0";
        TxtSusp.Text = "0";
        TxtMal.Text = "0";

        try
        {
            // Esegue lo scan in background per non bloccare la UI
            var reports = await Task.Run(() => _scanner.ScanActiveProcesses());

            var sortedReports = reports
                .OrderByDescending(r => r.Risk == RiskLevel.Malicious)
                .ThenByDescending(r => r.Risk == RiskLevel.Suspicious)
                .ThenBy(r => r.ProcessName)
                .Select(r => new ProcessReportViewModel(r))
                .ToList();

            foreach (var r in sortedReports)
            {
                ProcessReports.Add(r);
            }

            TxtTotal.Text = reports.Count.ToString();
            TxtSafe.Text = reports.Count(r => r.Risk == RiskLevel.Safe).ToString();
            TxtSusp.Text = reports.Count(r => r.Risk == RiskLevel.Suspicious).ToString();
            TxtMal.Text = reports.Count(r => r.Risk == RiskLevel.Malicious).ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Errore durante la scansione: {ex.Message}", "Errore", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            // UI Ready state
            ScanButton.IsEnabled = true;
            BtnText.Text = "Avvia Scansione";
            BtnIcon.Text = "⚡ ";
        }
    }
}

// Wrapper ViewModel per gestire i colori e i testi nella WPF DataGrid
public class ProcessReportViewModel
{
    private readonly ProcessReport _report;

    public ProcessReportViewModel(ProcessReport report)
    {
        _report = report;
    }

    public int ProcessId => _report.ProcessId;
    public string ProcessName => _report.ProcessName;
    public string FilePath => _report.FilePath ?? "Accesso Negato";

    public string SignatureStatusText => _report.IsSigned 
        ? (_report.IsValidSignature ? "Valida" : "Non Valida") 
        : "Nessuna";

    public SolidColorBrush SignatureColorBrush => _report.IsSigned 
        ? (_report.IsValidSignature ? new SolidColorBrush(Color.FromRgb(16, 185, 129)) : new SolidColorBrush(Color.FromRgb(245, 158, 11))) 
        : new SolidColorBrush(Color.FromRgb(148, 163, 184));

    public string RiskStatusText => _report.Risk switch
    {
        RiskLevel.Safe => "SICURO",
        RiskLevel.Suspicious => "SOSPETTO",
        RiskLevel.Malicious => "MINACCIA",
        _ => "SCONOSCIUTO"
    };

    public SolidColorBrush RiskColorBrush => _report.Risk switch
    {
        RiskLevel.Safe => new SolidColorBrush(Color.FromRgb(16, 185, 129)),
        RiskLevel.Suspicious => new SolidColorBrush(Color.FromRgb(245, 158, 11)),
        RiskLevel.Malicious => new SolidColorBrush(Color.FromRgb(239, 68, 68)),
        _ => new SolidColorBrush(Color.FromRgb(148, 163, 184))
    };

    public SolidColorBrush RiskBgBrush => _report.Risk switch
    {
        RiskLevel.Safe => new SolidColorBrush(Color.FromArgb(25, 16, 185, 129)),
        RiskLevel.Suspicious => new SolidColorBrush(Color.FromArgb(25, 245, 158, 11)),
        RiskLevel.Malicious => new SolidColorBrush(Color.FromArgb(25, 239, 68, 68)),
        _ => new SolidColorBrush(Color.FromArgb(12, 255, 255, 255))
    };
    
    public SolidColorBrush RiskBorderBrush => _report.Risk switch
    {
        RiskLevel.Safe => new SolidColorBrush(Color.FromArgb(76, 16, 185, 129)),
        RiskLevel.Suspicious => new SolidColorBrush(Color.FromArgb(76, 245, 158, 11)),
        RiskLevel.Malicious => new SolidColorBrush(Color.FromArgb(76, 239, 68, 68)),
        _ => new SolidColorBrush(Color.FromArgb(25, 255, 255, 255))
    };
}
