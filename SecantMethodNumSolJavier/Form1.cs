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

    private readonly SecantSolver _solver = new();
    private readonly OutputTableManager _tableManager;
    private readonly SecantGraphManager _graphManager;
    private readonly ToolTip _splitterToolTip = new();

    private IReadOnlyList<SecantIteration> _lastIterations = [];
    private SecantResult? _lastResult;
    private string _lastExpression = string.Empty;
    private double _lastX1;
    private double _lastX2;
    private double _lastEa;
    private int? _lastK;
    private ErrorMetricType _lastMetric = ErrorMetricType.Absolute;
    private int _lastDecimals = 5;

    public Form1()
    {
        InitializeComponent();

        _tableManager = new OutputTableManager(outputTable);
        _graphManager = new SecantGraphManager(graphingTable);

        var splitter = Controls.Find("splitContainer1", true).OfType<SplitContainer>().FirstOrDefault();
        if (splitter is not null)
        {
            StyleSplitter(splitter);
        }

        WireEvents();
        ConfigureErrorChoices();
        SyncErrorMetricUI();
        previewEQ.Text = PreviewFormatter.Format(txtBoxFX.Text);
        rootAtEALabel.Text = DefaultRootHeader;
        lblFXRoot.Text = "0.00000";
    }

    private void StyleSplitter(SplitContainer splitter)
    {
        splitter.SplitterWidth = 10;
        splitter.BackColor = Color.FromArgb(226, 226, 230);
        _splitterToolTip.SetToolTip(splitter, "Drag up or down to resize Output Table and Graph");

        splitter.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            int w = splitter.Width;
            int h = splitter.Height;

            using var bgBrush = new SolidBrush(Color.FromArgb(226, 226, 230));
            g.FillRectangle(bgBrush, 0, 0, w, h);

            using var borderPen = new Pen(Color.FromArgb(190, 190, 196), 1);
            g.DrawLine(borderPen, 0, 0, w, 0);
            g.DrawLine(borderPen, 0, h - 1, w, h - 1);

            using var dotBrush = new SolidBrush(Color.FromArgb(115, 115, 125));
            int centerX = w / 2;
            int centerY = h / 2;
            int dotSize = 3;
            int spacing = 8;

            for (int offset = -spacing; offset <= spacing; offset += spacing)
            {
                g.FillEllipse(dotBrush, centerX + offset - dotSize / 2, centerY - dotSize / 2, dotSize, dotSize);
            }
        };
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
        btnSolve.Click += BtnSolve_Click;
        btnLoadSample.Click += BtnLoadSample_Click;
        btnClear.Click += BtnClear_Click;
        btnCopyRoot.Click += BtnCopyRoot_Click;
        btnExportCSV.Click += BtnExportCSV_Click;
        outputTable.CellClick += OutputTable_CellClick;
    }

    private void BtnCopyRoot_Click(object? sender, EventArgs e)
    {
        string textToCopy = lblFXRoot.Text.Trim();
        if (string.IsNullOrWhiteSpace(textToCopy)
            || textToCopy is "0.00000" or "Error" or "Ea not met")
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
        txtBoxK.Text = string.Empty; // Optional: runs until Ea is met
        txtBoxDeciPlaces.Text = "5";
        comboBoxErrorChoice.SelectedIndex = 0;
        SyncErrorMetricUI();
        previewEQ.Text = PreviewFormatter.Format(txtBoxFX.Text);
        rootAtEALabel.Text = DefaultRootHeader;
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _lastIterations = [];
        _lastResult = null;
        _lastExpression = string.Empty;
        txtBoxFX.Clear();
        txtBoxX1.Clear();
        txtBoxX2.Clear();
        txtBoxEA.Clear();
        txtBoxK.Clear();
        txtBoxDeciPlaces.Text = "5";
        comboBoxErrorChoice.SelectedIndex = 0;
        SyncErrorMetricUI();
        rootAtEALabel.Text = DefaultRootHeader;
        lblFXRoot.Text = "0.00000";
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

            int decimals = 5;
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

            SecantResult result = _solver.Solve(fx, x1, x2, ea, k, metric);
            _lastIterations = result.Iterations;
            _lastResult = result;
            _lastExpression = fx;
            _lastX1 = x1;
            _lastX2 = x2;
            _lastEa = ea;
            _lastK = k;
            _lastMetric = metric;
            _lastDecimals = decimals;

            string eaFormatted = ea.ToString(CultureInfo.InvariantCulture);
            _tableManager.Populate(result.Iterations, decimals, metric, eaFormatted);
            _graphManager.Render(fx, x1, x2, result.Iterations, result.Root);

            rootAtEALabel.Text = $"Root at Ea <= {eaFormatted} is:";

            if (result.Converged)
            {
                lblFXRoot.Text = result.Root.ToString($"F{decimals}", CultureInfo.InvariantCulture);
            }
            else
            {
                lblFXRoot.Text = "Ea not met";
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
}