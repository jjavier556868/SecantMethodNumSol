using System.Globalization;
using SecantMethodNumSolJavier.Models;
using SecantMethodNumSolJavier.Solvers;
using SecantMethodNumSolJavier.UI;

namespace SecantMethodNumSolJavier;

public partial class Form1 : Form
{
    private const string DefaultRootHeader = "Root at Ea <= ___ is:";
    private const string AbsoluteErrorPlaceholder = "Enter absolute error tolerance...";
    private const string RelativeErrorPlaceholder = "Enter relative error tolerance...";
    private const int DefaultDecimalPlaces = 6;
    private const string DecimalPlacesPlaceholder = "6 decimal places by default";

    private readonly SecantSolver _solver = new();
    private readonly OutputTableManager _tableManager;
    private readonly SecantGraphManager _graphManager;
    private readonly SplitContainerGripManager _splitterGripManager;
    private readonly ToolTip _buttonToolTip = new();

    private IReadOnlyList<SecantIteration> _lastIterations = [];
    private SecantResult? _lastResult;
    private string _lastExpression = string.Empty;
    private double _lastX1;
    private double _lastX2;
    private double _lastEa;
    private int? _lastK;
    private ErrorMetricType _lastMetric = ErrorMetricType.Absolute;
    private ErrorBasisType _lastBasis = ErrorBasisType.FunctionDifference;
    private int _lastDecimals = DefaultDecimalPlaces;
    private bool _isUpdatingRoundCheckbox;

    public Form1()
    {
        InitializeComponent();

        _tableManager = new OutputTableManager(outputTable);
        _graphManager = new SecantGraphManager(graphingTable);
        _splitterGripManager = new SplitContainerGripManager(splitContainer1, splitterWidth: 12);

        ConfigureOutputTableSelection();
        WireEvents();
        ConfigureButtonTooltips();
        ConfigureErrorChoices();
        ConfigureBasisChoices();
        SyncErrorMetricUI();
        txtBoxDeciPlaces.PlaceholderText = DecimalPlacesPlaceholder;
        previewEQ.Text = PreviewFormatter.Format(txtBoxFX.Text);
        rootAtEALabel.Text = DefaultRootHeader;
        lblFXRoot.Text = FormatZeroRoot(DefaultDecimalPlaces);
    }

    private void ConfigureButtonTooltips()
    {
        _buttonToolTip.AutoPopDelay = 8000;
        _buttonToolTip.InitialDelay = 350;
        _buttonToolTip.ReshowDelay = 150;
        _buttonToolTip.ShowAlways = true;

        _buttonToolTip.SetToolTip(btnSolve, "Calculate the root using the Secant Method.");
        _buttonToolTip.SetToolTip(btnLoadSample, "Load sample inputs: f(x) = x^3 - x - 2, x1 = 1, x2 = 2, Ea = 0.001.");
        _buttonToolTip.SetToolTip(btnClear, "Clear all inputs, table rows, graph plots, and reset defaults.");
        _buttonToolTip.SetToolTip(btnCopyRoot, "Copy the calculated root value to the clipboard.");
        _buttonToolTip.SetToolTip(btnExportCSV, "Save the inputs and iteration table to a CSV file.");
    }

    private void ConfigureOutputTableSelection()
    {
        outputTable.SelectionMode = DataGridViewSelectionMode.CellSelect;
        outputTable.MultiSelect = true;
        outputTable.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

        var menu = new ContextMenuStrip();
        var copyCellItem = new ToolStripMenuItem("Copy Cell Value");

        copyCellItem.Click += (_, _) =>
        {
            if (outputTable.CurrentCell?.Value is { } val)
            {
                Clipboard.SetText(val.ToString() ?? string.Empty);
            }
        };

        menu.Items.Add(copyCellItem);
        outputTable.ContextMenuStrip = menu;
    }

    private static string FormatZeroRoot(int decimals)
    {
        int clamped = Math.Clamp(decimals, 0, 15);
        return 0.0.ToString($"F{clamped}", CultureInfo.InvariantCulture);
    }

    private void ConfigureErrorChoices()
    {
        comboBoxErrorChoice.DropDownStyle = ComboBoxStyle.DropDownList;

        if (comboBoxErrorChoice.Items.Count == 0)
        {
            comboBoxErrorChoice.Items.Add("Absolute Error");
            comboBoxErrorChoice.Items.Add("Relative Error (%)");
        }
        comboBoxErrorChoice.SelectedIndex = 0;
    }

    private void ConfigureBasisChoices()
    {
        cBoxBasisErrorComp.DropDownStyle = ComboBoxStyle.DropDownList;

        if (cBoxBasisErrorComp.Items.Count == 0)
        {
            cBoxBasisErrorComp.Items.Add("|y_new - y_old|");
            cBoxBasisErrorComp.Items.Add("|x_new - x_old|");
        }

        cBoxBasisErrorComp.SelectedIndex = 0;
    }

    private ErrorBasisType GetSelectedBasis()
    {
        return cBoxBasisErrorComp.SelectedIndex == 1
            ? ErrorBasisType.VariableDifference
            : ErrorBasisType.FunctionDifference;
    }

    private void SyncErrorMetricUI()
    {
        bool isRelative = comboBoxErrorChoice.SelectedIndex == 1;
        ErrorMetricType metric = isRelative ? ErrorMetricType.RelativePercent : ErrorMetricType.Absolute;

        labelTypeError.Text = isRelative ? "Re" : "Ea";
        txtBoxEA.PlaceholderText = isRelative ? RelativeErrorPlaceholder : AbsoluteErrorPlaceholder;

        string eaText = string.IsNullOrWhiteSpace(txtBoxEA.Text) ? "___" : txtBoxEA.Text.Trim();
        _tableManager.UpdateHeaders(metric, eaText);
    }

    private void WireEvents()
    {
        txtBoxFX.TextChanged += (_, _) => previewEQ.Text = PreviewFormatter.Format(txtBoxFX.Text);
        comboBoxErrorChoice.SelectedIndexChanged += (_, _) => SyncErrorMetricUI();
        txtBoxEA.TextChanged += (_, _) => SyncErrorMetricUI();
        checkBoxRound.CheckedChanged += CheckBoxRound_CheckedChanged;
        btnSolve.Click += BtnSolve_Click;
        btnLoadSample.Click += BtnLoadSample_Click;
        btnClear.Click += BtnClear_Click;
        btnCopyRoot.Click += BtnCopyRoot_Click;
        btnExportCSV.Click += BtnExportCSV_Click;
        outputTable.CellClick += OutputTable_CellClick;
    }

    private void CheckBoxRound_CheckedChanged(object? sender, EventArgs e)
    {
        if (_isUpdatingRoundCheckbox)
            return;

        bool targetChecked = checkBoxRound.Checked;
        string actionText = targetChecked
            ? "enable rounding of all intermediate x and f(x) values to the selected decimal places between iterations?"
            : "disable intermediate rounding and use full double precision between iterations?";

        DialogResult choice = MessageBox.Show(
            this,
            $"Are you sure you want to {actionText}",
            "Confirm Intermediate Rounding",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (choice != DialogResult.Yes)
        {
            _isUpdatingRoundCheckbox = true;
            checkBoxRound.Checked = !targetChecked;
            _isUpdatingRoundCheckbox = false;
        }
    }

    private void BtnCopyRoot_Click(object? sender, EventArgs e)
    {
        string textToCopy = lblFXRoot.Text.Trim();
        string zeroRoot = FormatZeroRoot(_lastDecimals);
        if (string.IsNullOrWhiteSpace(textToCopy)
            || textToCopy == zeroRoot
            || textToCopy is "0.00000" or "0.000000" or "Error" or "Ea not met" or "Re not met")
        {
            MessageBox.Show("Solve a valid function first before copying the root.", "Copy Root",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        Clipboard.SetText(textToCopy);
        MessageBox.Show($"Copied root ({textToCopy}) to clipboard.", "Copied",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BtnExportCSV_Click(object? sender, EventArgs e)
    {
        if (_lastResult is null || _lastIterations.Count == 0)
        {
            MessageBox.Show("No iteration data to export. Run Solve first.", "Export CSV",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Export Secant Iterations to CSV",
            Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
            DefaultExt = "csv",
            AddExtension = true,
            FileName = "secant_iterations.csv"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            CsvExporter.Export(
                dialog.FileName,
                _lastExpression,
                _lastX1,
                _lastX2,
                _lastEa,
                _lastK,
                _lastMetric,
                _lastBasis,
                _lastDecimals,
                _lastResult);

            MessageBox.Show("CSV exported successfully.", "Export Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to export CSV: {ex.Message}", "Export Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OutputTable_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= _lastIterations.Count)
            return;

        _graphManager.SelectIteration(_lastIterations[e.RowIndex]);
    }

    private void BtnLoadSample_Click(object? sender, EventArgs e)
    {
        txtBoxFX.Text = "x^3 - x - 2";
        txtBoxX1.Text = "1";
        txtBoxX2.Text = "2";
        txtBoxEA.Text = "0.001";
        txtBoxK.Text = string.Empty;
        txtBoxDeciPlaces.Text = DefaultDecimalPlaces.ToString(CultureInfo.InvariantCulture);
        comboBoxErrorChoice.SelectedIndex = 0;
        cBoxBasisErrorComp.SelectedIndex = 0;
        SyncErrorMetricUI();
        previewEQ.Text = PreviewFormatter.Format(txtBoxFX.Text);
        rootAtEALabel.Text = DefaultRootHeader;
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _lastIterations = [];
        _lastResult = null;
        _lastExpression = string.Empty;
        _lastDecimals = DefaultDecimalPlaces;
        _lastBasis = ErrorBasisType.FunctionDifference;
        txtBoxFX.Clear();
        txtBoxX1.Clear();
        txtBoxX2.Clear();
        txtBoxEA.Clear();
        txtBoxK.Clear();
        txtBoxDeciPlaces.Text = DefaultDecimalPlaces.ToString(CultureInfo.InvariantCulture);
        comboBoxErrorChoice.SelectedIndex = 0;
        cBoxBasisErrorComp.SelectedIndex = 0;
        _isUpdatingRoundCheckbox = true;
        checkBoxRound.Checked = false;
        _isUpdatingRoundCheckbox = false;
        SyncErrorMetricUI();
        rootAtEALabel.Text = DefaultRootHeader;
        lblFXRoot.Text = FormatZeroRoot(DefaultDecimalPlaces);
        _tableManager.Clear();
        _graphManager.Clear();
        previewEQ.Text = PreviewFormatter.Format(null);
    }

    private void BtnSolve_Click(object? sender, EventArgs e)
    {
        try
        {
            string fx = txtBoxFX.Text.Trim();
            if (string.IsNullOrWhiteSpace(fx))
                throw new ArgumentException("Please enter a function f(x).");

            if (!TryParseDouble(txtBoxX1.Text, out double x1))
                throw new FormatException("Please enter a valid number for x1.");

            if (!TryParseDouble(txtBoxX2.Text, out double x2))
                throw new FormatException("Please enter a valid number for x2.");

            if (!TryParseDouble(txtBoxEA.Text, out double ea) || ea < 0)
                throw new FormatException("Please enter a valid non-negative number for Ea.");

            int? k = null;
            if (!string.IsNullOrWhiteSpace(txtBoxK.Text))
            {
                if (!int.TryParse(txtBoxK.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsedK) || parsedK <= 0)
                    throw new FormatException("Please enter a valid positive whole number for k, or leave it blank to follow Ea.");

                k = parsedK;
            }

            int decimals = DefaultDecimalPlaces;
            if (!string.IsNullOrWhiteSpace(txtBoxDeciPlaces.Text))
            {
                if (!int.TryParse(txtBoxDeciPlaces.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out decimals)
                    || decimals < 0 || decimals > 15)
                {
                    throw new FormatException("Decimal places must be between 0 and 15.");
                }
            }

            ErrorMetricType metric = comboBoxErrorChoice.SelectedIndex == 1
                ? ErrorMetricType.RelativePercent
                : ErrorMetricType.Absolute;

            ErrorBasisType basis = GetSelectedBasis();
            bool roundIntermediate = checkBoxRound.Checked;

            SecantResult result = _solver.Solve(
                fx,
                x1,
                x2,
                ea,
                k,
                metric,
                basis,
                roundIntermediate,
                decimals);

            _lastIterations = result.Iterations;
            _lastResult = result;
            _lastExpression = fx;
            _lastX1 = x1;
            _lastX2 = x2;
            _lastEa = ea;
            _lastK = k;
            _lastMetric = metric;
            _lastBasis = basis;
            _lastDecimals = decimals;

            string symbol = metric == ErrorMetricType.RelativePercent ? "Re" : "Ea";
            string eaFormatted = ea.ToString(CultureInfo.InvariantCulture);
            _tableManager.Populate(result.Iterations, decimals, metric, eaFormatted);
            _graphManager.Render(fx, x1, x2, result.Iterations, result.Root);

            rootAtEALabel.Text = $"Root at {symbol} <= {eaFormatted} is:";

            if (result.Converged)
            {
                lblFXRoot.Text = result.Root.ToString($"F{decimals}", CultureInfo.InvariantCulture);
            }
            else
            {
                lblFXRoot.Text = $"{symbol} not met";
                MessageBox.Show(result.StatusMessage, "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            _lastIterations = [];
            _lastResult = null;
            rootAtEALabel.Text = DefaultRootHeader;
            lblFXRoot.Text = "Error";
            MessageBox.Show(ex.Message, "Input / Calculation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static bool TryParseDouble(string text, out double value)
    {
        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _buttonToolTip.Dispose();
        _splitterGripManager.Dispose();
        base.OnFormClosed(e);
    }
}