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
        ErrorBasisType errorBasis,
        int decimalPlaces,
        SecantResult result)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Target file path cannot be empty.", nameof(filePath));

        string fmt = $"F{Math.Clamp(decimalPlaces, 0, 15)}";
        bool isRelative = errorMetric == ErrorMetricType.RelativePercent;
        string metricLabel = isRelative ? "Relative Error (%)" : "Absolute Error";
        string basisLabel = errorBasis == ErrorBasisType.VariableDifference
            ? "abs(x_new - x_old)"
            : "abs(f(x_new) - f(x_old))";
        string errColumnHeader = isRelative ? "Re (%)" : "Ea";
        string condColumnHeader = isRelative
            ? $"Re <= {eaTolerance.ToString(CultureInfo.InvariantCulture)}?"
            : $"Ea <= {eaTolerance.ToString(CultureInfo.InvariantCulture)}?";

        var sb = new StringBuilder();

        // Metadata / Summary block
        sb.AppendLine($"Function f(x),{Escape(fxExpression)}");
        sb.AppendLine($"Initial x1,{x1.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Initial x2,{x2.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Tolerance,{eaTolerance.ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Max Iterations (k),{(maxIterations.HasValue ? maxIterations.Value.ToString(CultureInfo.InvariantCulture) : "Auto")}");
        sb.AppendLine($"Error Metric,{Escape(metricLabel)}");
        sb.AppendLine($"Error Basis,{Escape(basisLabel)}");
        sb.AppendLine($"Decimal Places,{Math.Clamp(decimalPlaces, 0, 15).ToString(CultureInfo.InvariantCulture)}");
        sb.AppendLine($"Converged,{(result.Converged ? "Yes" : "No")}");
        sb.AppendLine($"Result Root,{(result.Converged ? result.Root.ToString(fmt, CultureInfo.InvariantCulture) : "N/A")}");
        sb.AppendLine($"Status,{Escape(result.StatusMessage)}");
        sb.AppendLine();

        // Iteration table header
        sb.AppendLine($"k,x1,x2,xnew,f(x1),f(x2),f(new),{Escape(errColumnHeader)},{Escape(condColumnHeader)}");

        foreach (SecantIteration item in result.Iterations)
        {
            bool hasError = item.Error.HasValue && double.IsFinite(item.Error.Value);
            string errStr = hasError
                ? item.Error!.Value.ToString(fmt, CultureInfo.InvariantCulture)
                : string.Empty;
            string condStr = hasError
                ? (item.MeetsTolerance ? "Yes" : "No")
                : string.Empty;

            sb.AppendLine(string.Join(",",
                item.Iteration.ToString(CultureInfo.InvariantCulture),
                item.X1.ToString(fmt, CultureInfo.InvariantCulture),
                item.X2.ToString(fmt, CultureInfo.InvariantCulture),
                item.XNew.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx1.ToString(fmt, CultureInfo.InvariantCulture),
                item.Fx2.ToString(fmt, CultureInfo.InvariantCulture),
                item.FxNew.ToString(fmt, CultureInfo.InvariantCulture),
                errStr,
                condStr));
        }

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