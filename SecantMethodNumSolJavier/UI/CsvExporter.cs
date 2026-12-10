using System.Globalization;
using System.Text;
using SecantMethodNumSolJavier.Models;
using SecantMethodNumSolJavier.Solvers;

namespace SecantMethodNumSolJavier.UI;

public static class CsvExporter
{
    public static void Export(
        string filePath,
        string fxExpression,
        double x1,
        double x2,
        double eaTolerance,
        int? maxIterations,
        ErrorMetricType errorMetric,
        int decimalPlaces,
        SecantResult result)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Target file path cannot be empty.", nameof(filePath));

        string fmt = $"F{Math.Clamp(decimalPlaces, 0, 15)}";
        var sb = new StringBuilder();

        // Metadata / Summary block
        sb.AppendLine($"Function f(x),{Escape(fxExpression)}");
        sb.AppendLine($"Initial x1,{x1.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Initial x2,{x2.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Error Tolerance (Ea),{eaTolerance.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Max Iterations (k),{(maxIterations.HasValue ? maxIterations.Value.ToString(CultureInfo.InvariantCulture) : "Auto (Ea)")}");
        sb.AppendLine($"Error Metric,{Escape(errorMetric == ErrorMetricType.RelativePercent ? "Relative Error (%)" : "Absolute Error")}");
        sb.AppendLine($"Converged,{(result.Converged ? "Yes" : "No")}");
        sb.AppendLine($"Result Root,{result.Root.ToString(fmt, CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Status,{Escape(result.StatusMessage)}");
        sb.AppendLine();

        // Iteration table header
        sb.AppendLine("Iteration,x1,x2,xnew,f(x1),f(x2),f(new),Ea,Ea <= Ea?");

        foreach (SecantIteration item in result.Iterations)
        {
            sb.AppendLine(string.Join(",",
                item.Iteration.ToString(CultureInfo.InvariantCulture),
                item.X1.ToString(fmt, CultureInfo.InvariantCulture),
                item.X2.ToString(fmt, CultureInfo.InvariantCulture),
                item.XNew.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx1.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx2.ToString(fmt, CultureInfo.InvariantCulture),
                item.FxNew.ToString(fmt, CultureInfo.InvariantCulture),
                item.Error.ToString(fmt, CultureInfo.InvariantCulture),
                item.MeetsTolerance ? "Yes" : "No"));
        }

        // UTF-8 with BOM helps Excel open special characters cleanly
        File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    private static string Escape(string? value)
    {
        if (string.IsNullOrEmpty(value))
            return "\"\"";

        if (value.Contains('"') || value.Contains(',') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}