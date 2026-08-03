using NetworkScanner.Models;
using NetworkScanner.Services;

namespace NetworkScanner.UI;

public partial class Form1 : Form
{
    private List<ScanResult> _results = new();
    private readonly bool _autoScanOnShown;

    public Form1() : this(null, true)
    {
    }

    public Form1(IReadOnlyList<ScanResult>? initialResults) : this(initialResults, false)
    {
    }

    private Form1(IReadOnlyList<ScanResult>? initialResults, bool autoScanOnShown)
    {
        _autoScanOnShown = autoScanOnShown;
        InitializeComponent();
        resultsGrid.AutoGenerateColumns = true;
        detailsGrid.AutoGenerateColumns = true;
        Shown += Form1_Shown;

        if (initialResults is not null)
        {
            BindResults(initialResults.ToList());
        }
        else
        {
            UpdateDetailsGrid();
        }
    }

    private async void Form1_Shown(object? sender, EventArgs e)
    {
        if (!_autoScanOnShown)
        {
            return;
        }

        await RunScanAsync();
    }

    private async void scanButton_Click(object? sender, EventArgs e)
    {
        await RunScanAsync();
    }

    private async Task RunScanAsync()
    {
        var network = networkTextBox.Text.Trim();
        var timeout = (int)timeoutNumeric.Value;
        var threads = (int)threadsNumeric.Value;

        SetScanningState(true);
        AppendLog($"[{DateTime.Now:HH:mm:ss}] Starting scan for {network}...");

        try
        {
            var scanner = new NetworkScanner.Scanner.NetworkScanner(timeout, threads);
            var results = await scanner.ScanAsync(network);
            BindResults(results);
            statusLabel.Text = $"Done. {_results.Count} host(s) with data, {_results.Sum(r => r.OpenPortCount)} open port(s).";
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Scan completed with {_results.Count} result(s).");
        }
        catch (Exception ex)
        {
            statusLabel.Text = "Scan failed.";
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Error: {ex.Message}");
            MessageBox.Show(this, ex.Message, "Scan failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetScanningState(false);
        }
    }

    private void BindResults(List<ScanResult> results)
    {
        _results = results;
        resultsGrid.DataSource = null;
        resultsGrid.DataSource = _results;

        if (_results.Count > 0)
        {
            resultsGrid.ClearSelection();
            resultsGrid.Rows[0].Selected = true;
        }

        UpdateDetailsGrid();
        exportCsvButton.Enabled = _results.Any();
        exportJsonButton.Enabled = _results.Any();
        exportHtmlButton.Enabled = _results.Any();
    }

    private void exportCsvButton_Click(object? sender, EventArgs e)
    {
        ExportReport(report => report.ExportToCsv(), "CSV");
    }

    private void exportJsonButton_Click(object? sender, EventArgs e)
    {
        ExportReport(report => report.ExportToJson(), "JSON");
    }

    private void exportHtmlButton_Click(object? sender, EventArgs e)
    {
        ExportReport(report => report.ExportToHtml(), "HTML");
    }

    private void resultsGrid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateDetailsGrid();
    }

    private void resultsGrid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var openPortsColumn = resultsGrid.Columns[nameof(ScanResult.OpenPorts)];
        if (openPortsColumn is not null)
        {
            openPortsColumn.Visible = false;
        }

        var pingTimeColumn = resultsGrid.Columns[nameof(ScanResult.PingTime)];
        if (pingTimeColumn is not null)
        {
            pingTimeColumn.Visible = false;
        }

        var scanTimeColumn = resultsGrid.Columns[nameof(ScanResult.ScanTime)];
        if (scanTimeColumn is not null)
        {
            scanTimeColumn.Visible = false;
        }
    }

    private void SetScanningState(bool isScanning)
    {
        scanButton.Enabled = !isScanning;
        exportCsvButton.Enabled = !isScanning && _results.Any();
        exportJsonButton.Enabled = !isScanning && _results.Any();
        exportHtmlButton.Enabled = !isScanning && _results.Any();
        Cursor = isScanning ? Cursors.WaitCursor : Cursors.Default;
        statusLabel.Text = isScanning ? "Scanning..." : statusLabel.Text;
    }

    private void UpdateDetailsGrid()
    {
        var selectedResult = GetSelectedResult();
        if (selectedResult == null)
        {
            detailsGrid.DataSource = null;
            return;
        }

        detailsGrid.DataSource = selectedResult.OpenPorts
            .Select(port => new PortDisplayItem
            {
                Port = port.Port,
                Service = port.Service,
                Protocol = port.Protocol,
                State = port.State,
                Banner = port.Banner ?? string.Empty
            })
            .ToList();
    }

    private ScanResult? GetSelectedResult()
    {
        if (resultsGrid.CurrentRow?.DataBoundItem is ScanResult selectedResult)
        {
            return selectedResult;
        }

        return _results.FirstOrDefault();
    }

    private void ExportReport(Action<ReportGenerator> exportAction, string exportType)
    {
        if (!_results.Any())
        {
            MessageBox.Show(this, "Run a scan first.", "No data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            var reportGenerator = new ReportGenerator(_results);
            exportAction(reportGenerator);
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Exported {exportType} report.");
            MessageBox.Show(this, $"{exportType} report exported successfully.", "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            AppendLog($"[{DateTime.Now:HH:mm:ss}] Export failed: {ex.Message}");
            MessageBox.Show(this, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AppendLog(string message)
    {
        if (logBox.TextLength > 0)
        {
            logBox.AppendText(Environment.NewLine);
        }

        logBox.AppendText(message);
    }

    private sealed class PortDisplayItem
    {
        public int Port { get; set; }
        public string Service { get; set; } = string.Empty;
        public string Protocol { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Banner { get; set; } = string.Empty;
    }
}
