using System.Globalization;
using SecantMethodNumSolJavier.Models;
using SecantMethodNumSolJavier.Solvers;

namespace SecantMethodNumSolJavier.UI;

public sealed class OutputTableManager
{
    private static readonly Color HeaderBackColor = Color.FromArgb(63, 55, 145);
    private static readonly Color AlternatingRowColor = Color.FromArgb(246, 248, 252);
    private static readonly Color HighlightBackColor = Color.FromArgb(209, 250, 229);
    private static readonly Color HighlightForeColor = Color.FromArgb(6, 95, 70);

    private readonly DataGridView _grid;

    public OutputTableManager(DataGridView outputTable)
    {
        _grid = outputTable ?? throw new ArgumentNullException(nameof(outputTable));
        Configure();
    }

    private void Configure()
    {
        _grid.ReadOnly = true;
        _grid.EditMode = DataGridViewEditMode.EditProgrammatically;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.AllowUserToResizeRows = false;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersVisible = false;
        _grid.BackgroundColor = Color.White;
        _grid.BorderStyle = BorderStyle.None;
        _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _grid.GridColor = Color.FromArgb(226, 232, 240);
        _grid.EnableHeadersVisualStyles = false;
        _grid.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        _grid.RowTemplate.Height = 28;

        if (_grid.Parent is GroupBox && _grid.Dock == DockStyle.Fill)
        {
            _grid.Parent.Padding = new Padding(4, 14, 4, 4);
        }

        _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = HeaderBackColor,
            ForeColor = Color.White,
            SelectionBackColor = HeaderBackColor,
            SelectionForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            WrapMode = DataGridViewTriState.False,
            Padding = new Padding(4, 2, 4, 2)
        };
        _grid.ColumnHeadersHeight = 34;
        _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        var baseRowStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.FromArgb(30, 41, 59),
            SelectionBackColor = Color.FromArgb(219, 234, 254),
            SelectionForeColor = Color.FromArgb(15, 23, 42),
            Alignment = DataGridViewContentAlignment.MiddleRight,
            Padding = new Padding(4, 2, 6, 2)
        };

        var altRowStyle = new DataGridViewCellStyle(baseRowStyle)
        {
            BackColor = AlternatingRowColor
        };

        _grid.DefaultCellStyle = baseRowStyle;
        _grid.AlternatingRowsDefaultCellStyle = altRowStyle;

        _grid.Columns.Clear();

        var colIteration = new DataGridViewTextBoxColumn
        {
            Name = "colIteration",
            HeaderText = "k",
            FillWeight = 60,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(4, 2, 4, 2)
            }
        };
        _grid.Columns.Add(colIteration);

        AddNumericColumn("colX1", "x1", fillWeight: 105);
        AddNumericColumn("colX2", "x2", fillWeight: 105);
        AddNumericColumn("colXNew", "xnew", fillWeight: 105);
        AddNumericColumn("colFx1", "f(x1)", fillWeight: 115);
        AddNumericColumn("colFx2", "f(x2)", fillWeight: 115);
        AddNumericColumn("colFxNew", "f(new)", fillWeight: 115);
        AddNumericColumn("colEa", "Ea", fillWeight: 110);

        var colCondition = new DataGridViewTextBoxColumn
        {
            Name = "colCondition",
            HeaderText = "Ea <= ___",
            FillWeight = 110,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Padding = new Padding(4, 2, 4, 2)
            }
        };
        _grid.Columns.Add(colCondition);

        _grid.DataBindingComplete += (_, _) => _grid.ClearSelection();
    }

    private void AddNumericColumn(string name, string headerText, float fillWeight)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = headerText,
            FillWeight = fillWeight,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleRight,
                Padding = new Padding(4, 2, 6, 2)
            }
        };
        _grid.Columns.Add(col);
    }

    public void UpdateHeaders(ErrorMetricType metric, string toleranceDisplayValue)
    {
        bool isRelative = metric == ErrorMetricType.RelativePercent;
        string symbol = isRelative ? "Re" : "Ea";
        string valLabel = string.IsNullOrWhiteSpace(toleranceDisplayValue) ? "___" : toleranceDisplayValue.Trim();

        if (_grid.Columns.Contains("colEa"))
        {
            _grid.Columns["colEa"]!.HeaderText = isRelative ? "Re (%)" : "Ea";
        }

        if (_grid.Columns.Contains("colCondition"))
        {
            _grid.Columns["colCondition"]!.HeaderText = $"{symbol} <= {valLabel}";
        }
    }

    public void Clear()
    {
        _grid.Rows.Clear();
    }

    public void Populate(
        IEnumerable<SecantIteration> iterations,
        int decimalPlaces,
        ErrorMetricType metric = ErrorMetricType.Absolute,
        string? toleranceDisplayValue = null)
    {
        UpdateHeaders(metric, toleranceDisplayValue ?? "___");

        string fmt = $"F{Math.Clamp(decimalPlaces, 0, 15)}";
        bool isRelative = metric == ErrorMetricType.RelativePercent;
        _grid.Rows.Clear();

        foreach (SecantIteration item in iterations)
        {
            string formattedError = item.Error.HasValue && double.IsFinite(item.Error.Value)
                ? item.Error.Value.ToString(fmt, CultureInfo.InvariantCulture) + (isRelative ? "%" : string.Empty)
                : "N/A";

            string condText = item.Error.HasValue && double.IsFinite(item.Error.Value)
                ? (item.MeetsTolerance ? "Yes" : "No")
                : "N/A";

            int rowIndex = _grid.Rows.Add(
                item.Iteration.ToString(CultureInfo.InvariantCulture),
                item.X1.ToString(fmt, CultureInfo.InvariantCulture),
                item.X2.ToString(fmt, CultureInfo.InvariantCulture),
                item.XNew.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx1.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx2.ToString(fmt, CultureInfo.InvariantCulture),
                item.FxNew.ToString(fmt, CultureInfo.InvariantCulture),
                formattedError,
                condText
            );

            DataGridViewRow row = _grid.Rows[rowIndex];
            row.Cells["colIteration"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            row.Cells["colCondition"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            if (item.MeetsTolerance)
            {
                row.DefaultCellStyle.BackColor = HighlightBackColor;
                row.DefaultCellStyle.ForeColor = HighlightForeColor;
                row.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                row.Cells["colIteration"].Style.BackColor = HighlightBackColor;
                row.Cells["colIteration"].Style.ForeColor = HighlightForeColor;
                row.Cells["colIteration"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                row.Cells["colCondition"].Style.BackColor = HighlightBackColor;
                row.Cells["colCondition"].Style.ForeColor = HighlightForeColor;
                row.Cells["colCondition"].Style.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        _grid.ClearSelection();
    }
}