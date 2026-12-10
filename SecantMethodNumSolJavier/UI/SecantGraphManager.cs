using ScottPlot;
using ScottPlot.WinForms;
using SecantMethodNumSolJavier.Models;
using SecantMethodNumSolJavier.Solvers;

namespace SecantMethodNumSolJavier.UI;

public sealed class SecantGraphManager
{
    private const double MaxPlotCoordAbs = 1e4;
    private const double MaxPlotYAbs = 100.0;

    private readonly FormsPlot _plot = new() { Dock = DockStyle.Fill };

    private string _currentExpression = string.Empty;
    private double _currentX1;
    private double _currentX2;
    private double _currentRoot;
    private IReadOnlyList<SecantIteration> _currentIterations = [];

    public SecantGraphManager(Control graphingTable)
    {
        if (graphingTable is null)
            throw new ArgumentNullException(nameof(graphingTable));

        graphingTable.Controls.Clear();
        graphingTable.Controls.Add(_plot);
    }

    public void Clear()
    {
        _currentExpression = string.Empty;
        _currentIterations = [];
        _plot.Plot.Clear();
        _plot.Refresh();
    }

    public void Render(
        string fxExpression,
        double initialX1,
        double initialX2,
        IReadOnlyList<SecantIteration> iterations,
        double root,
        SecantIteration? selectedIteration = null)
    {
        _currentExpression = fxExpression;
        _currentX1 = initialX1;
        _currentX2 = initialX2;
        _currentIterations = iterations;
        _currentRoot = root;

        var evaluator = new ExpressionEvaluator(fxExpression);

        double safeX1 = Math.Clamp(initialX1, -MaxPlotCoordAbs, MaxPlotCoordAbs);
        double safeX2 = Math.Clamp(initialX2, -MaxPlotCoordAbs, MaxPlotCoordAbs);

        double center = double.IsFinite(root) && Math.Abs(root) <= MaxPlotCoordAbs
            ? root
            : Math.Clamp((safeX1 + safeX2) / 2.0, -10.0, 10.0);

        double spread = Math.Clamp(Math.Abs(safeX2 - safeX1) * 1.5, 4.0, 10.0);
        if (selectedIteration is not null && double.IsFinite(selectedIteration.X1) && double.IsFinite(selectedIteration.X2))
        {
            double iterSpan = Math.Abs(selectedIteration.X2 - selectedIteration.X1) * 1.25;
            spread = Math.Clamp(Math.Max(spread, iterSpan), 4.0, 15.0);
            center = Math.Clamp((selectedIteration.X1 + selectedIteration.X2) / 2.0, -MaxPlotCoordAbs, MaxPlotCoordAbs);
        }

        double minX = center - spread;
        double maxX = center + spread;

        const int sampleCount = 500;
        var xs = new List<double>(sampleCount);
        var ys = new List<double>(sampleCount);

        for (int i = 0; i < sampleCount; i++)
        {
            double x = minX + (maxX - minX) * i / (sampleCount - 1);
            try
            {
                double y = evaluator.Evaluate(x);
                if (double.IsFinite(y) && Math.Abs(y) <= 1e5)
                {
                    xs.Add(x);
                    ys.Add(y);
                }
            }
            catch
            {
                // Skip singularities or domain errors while plotting valid points
            }
        }

        _plot.Plot.Clear();

        if (xs.Count > 1)
        {
            var curve = _plot.Plot.Add.Scatter(xs.ToArray(), ys.ToArray());
            curve.LegendText = "f(x)";
            curve.LineWidth = 2;
        }

        var zeroAxis = _plot.Plot.Add.HorizontalLine(0);
        zeroAxis.LinePattern = LinePattern.Dashed;
        zeroAxis.LineWidth = 1;

        var validIterX = new List<double>();
        var validIterY = new List<double>();
        foreach (SecantIteration it in iterations)
        {
            if (double.IsFinite(it.XNew) && double.IsFinite(it.FxNew)
                && it.XNew >= minX && it.XNew <= maxX
                && Math.Abs(it.FxNew) <= MaxPlotYAbs)
            {
                validIterX.Add(it.XNew);
                validIterY.Add(it.FxNew);
            }
        }

        if (validIterX.Count > 0)
        {
            var iterMarkers = _plot.Plot.Add.Scatter(validIterX.ToArray(), validIterY.ToArray());
            iterMarkers.LegendText = "Iterations (xnew)";
            iterMarkers.LineWidth = 0;
            iterMarkers.MarkerSize = 6;
        }

        // Draw the secant line for the clicked row: (x1, f(x1)) -> (x2, f(x2))
        if (selectedIteration is not null
            && double.IsFinite(selectedIteration.X1) && double.IsFinite(selectedIteration.Fx1)
            && double.IsFinite(selectedIteration.X2) && double.IsFinite(selectedIteration.Fx2))
        {
            var secantLine = _plot.Plot.Add.Line(
                selectedIteration.X1,
                selectedIteration.Fx1,
                selectedIteration.X2,
                selectedIteration.Fx2);
            secantLine.LegendText = $"Secant (Iter {selectedIteration.Iteration})";
            secantLine.LineWidth = 2.5f;
            secantLine.LinePattern = LinePattern.Solid;
            secantLine.Color = Colors.DarkOrange;

            var endpoints = _plot.Plot.Add.Scatter(
                new[] { selectedIteration.X1, selectedIteration.X2 },
                new[] { selectedIteration.Fx1, selectedIteration.Fx2 });
            endpoints.LegendText = "(x1, f(x1)), (x2, f(x2))";
            endpoints.LineWidth = 0;
            endpoints.MarkerSize = 8;
            endpoints.Color = Colors.DarkOrange;

            if (double.IsFinite(selectedIteration.XNew))
            {
                var nextIntercept = _plot.Plot.Add.Marker(selectedIteration.XNew, 0);
                nextIntercept.LegendText = "xnew on y=0";
                nextIntercept.Size = 8;
                nextIntercept.Color = Colors.Purple;
            }
        }

        try
        {
            double fyRoot = evaluator.Evaluate(root);
            if (double.IsFinite(root) && double.IsFinite(fyRoot)
                && Math.Abs(root) <= MaxPlotCoordAbs && Math.Abs(fyRoot) <= MaxPlotYAbs)
            {
                var rootMarker = _plot.Plot.Add.Marker(root, fyRoot);
                rootMarker.LegendText = "Root";
                rootMarker.Size = 10;
            }
        }
        catch
        {
            // Ignore if root evaluation fails at a boundary
        }

        _plot.Plot.XLabel("x");
        _plot.Plot.YLabel("f(x)");
        _plot.Plot.ShowLegend();
        _plot.Plot.Axes.SetLimitsX(minX, maxX);

        double minY = -20.0;
        double maxY = 20.0;
        if (ys.Count > 0)
        {
            var visibleYs = ys.Where(v => Math.Abs(v) <= MaxPlotYAbs).ToList();
            if (selectedIteration is not null)
            {
                if (double.IsFinite(selectedIteration.Fx1) && Math.Abs(selectedIteration.Fx1) <= MaxPlotYAbs)
                    visibleYs.Add(selectedIteration.Fx1);
                if (double.IsFinite(selectedIteration.Fx2) && Math.Abs(selectedIteration.Fx2) <= MaxPlotYAbs)
                    visibleYs.Add(selectedIteration.Fx2);
            }

            if (visibleYs.Count > 1)
            {
                double dataMin = visibleYs.Min();
                double dataMax = visibleYs.Max();
                double pad = Math.Max(2.0, (dataMax - dataMin) * 0.15);
                minY = Math.Max(-MaxPlotYAbs, dataMin - pad);
                maxY = Math.Min(MaxPlotYAbs, dataMax + pad);
            }
        }

        _plot.Plot.Axes.SetLimitsY(minY, maxY);
        _plot.Refresh();
    }

    public void SelectIteration(SecantIteration? iteration)
    {
        if (string.IsNullOrWhiteSpace(_currentExpression))
            return;

        Render(_currentExpression, _currentX1, _currentX2, _currentIterations, _currentRoot, iteration);
    }
}