using SecantMethodNumSolJavier.Models;

namespace SecantMethodNumSolJavier.Solvers;

public enum ErrorMetricType
{
    Absolute,
    RelativePercent
}

public sealed class SecantSolver
{
    private const int SafetyMaxIterations = 1000;
    private const double MaxInitialGuessAbs = 1e6;
    private const double MaxCoordinateAbs = 1e7;
    private const double MaxStepAbs = 1e6;
    private const double ResidualTolerance = 1e-2;

    public SecantResult Solve(
        string fxExpression,
        double x1,
        double x2,
        double eaTolerance,
        int? maxIterations,
        ErrorMetricType errorMetric,
        ErrorBasisType errorBasis = ErrorBasisType.FunctionDifference)
    {
        if (!double.IsFinite(x1) || !double.IsFinite(x2)
            || Math.Abs(x1) > MaxInitialGuessAbs || Math.Abs(x2) > MaxInitialGuessAbs)
        {
            throw new ArgumentOutOfRangeException(
                nameof(x1),
                $"Initial guesses x1 and x2 must be finite and within [{-MaxInitialGuessAbs}, {MaxInitialGuessAbs}] to avoid extreme secant slopes.");
        }

        if (!double.IsFinite(eaTolerance) || eaTolerance < 0)
            throw new ArgumentOutOfRangeException(nameof(eaTolerance), "Error tolerance cannot be negative.");

        if (maxIterations.HasValue && maxIterations.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Number of iterations (k) must be greater than 0.");

        int iterationLimit = maxIterations ?? SafetyMaxIterations;
        bool hasExplicitLimit = maxIterations.HasValue;

        var evaluator = new ExpressionEvaluator(fxExpression);
        var iterations = new List<SecantIteration>();

        double currX1 = x1;
        double currX2 = x2;
        double? prevXNew = null;
        double? prevFxNew = null;
        double? currentError = null;
        bool converged = false;
        bool stalledWithoutRoot = false;

        string metricSymbol = errorMetric == ErrorMetricType.RelativePercent ? "Re" : "Ea";
        string status = hasExplicitLimit
            ? $"Stopped after {iterationLimit} iteration(s) without meeting {metricSymbol} tolerance."
            : $"Reached safety limit ({SafetyMaxIterations} iterations) without meeting {metricSymbol} tolerance.";

        for (int k = 0; k < iterationLimit; k++)
        {
            double fx1 = evaluator.Evaluate(currX1);
            double fx2 = evaluator.Evaluate(currX2);

            double denominator = fx1 - fx2;
            if (Math.Abs(denominator) < 1e-15)
            {
                throw new DivideByZeroException(
                    $"Secant division by zero at iteration k = {k}: f(x1) - f(x2) = 0.");
            }

            double xNew = currX2 - (fx2 * (currX1 - currX2)) / denominator;

            if (double.IsNaN(xNew) || double.IsInfinity(xNew))
                throw new ArithmeticException($"Iteration k = {k} produced a non-finite value.");

            if (Math.Abs(xNew) > MaxCoordinateAbs || Math.Abs(xNew - currX2) > MaxStepAbs)
            {
                throw new ArithmeticException(
                    $"Secant method diverged or took an out-of-range jump at iteration k = {k} (xnew = {xNew:G6}). Try closer initial guesses.");
            }

            double fxNew = evaluator.Evaluate(xNew);

            // k = 0 has no prior iteration value to compare against
            double? stepError = null;
            bool errorConditionMet = false;
            bool nearZeroFunction = false;
            bool meetsTolerance = false;

            if (k > 0 && prevXNew.HasValue && prevFxNew.HasValue)
            {
                stepError = ComputeError(
                    xNew,
                    prevXNew.Value,
                    fxNew,
                    prevFxNew.Value,
                    errorMetric,
                    errorBasis);

                currentError = stepError;
                errorConditionMet = stepError.HasValue
                    && double.IsFinite(stepError.Value)
                    && stepError.Value <= eaTolerance;
                nearZeroFunction = Math.Abs(fxNew) <= ResidualTolerance;
                meetsTolerance = errorConditionMet && nearZeroFunction;
            }

            iterations.Add(new SecantIteration
            {
                Iteration = k,
                X1 = currX1,
                X2 = currX2,
                XNew = xNew,
                Fx1 = fx1,
                Fx2 = fx2,
                FxNew = fxNew,
                Error = stepError,
                MeetsTolerance = meetsTolerance
            });

            prevXNew = xNew;
            prevFxNew = fxNew;
            currX1 = currX2;
            currX2 = xNew;

            if (meetsTolerance)
            {
                converged = true;
                status = $"Converged at iteration k = {k} ({metricSymbol} <= {eaTolerance}).";
                break;
            }

            if (errorConditionMet && !nearZeroFunction)
            {
                stalledWithoutRoot = true;
                status = $"Error met {metricSymbol} tolerance at iteration k = {k}, but f(xnew) = {fxNew:G6} is not near 0 (possible out-of-range stall).";
                break;
            }
        }

        double lastRoot = iterations.Count > 0 ? iterations[^1].XNew : currX2;

        return new SecantResult
        {
            Root = lastRoot,
            FinalError = currentError.HasValue && double.IsFinite(currentError.Value) ? currentError.Value : null,
            IterationsExecuted = iterations.Count,
            Converged = converged && !stalledWithoutRoot,
            StatusMessage = status
        }.WithIterations(iterations);
    }

    private static double? ComputeError(
        double xNew,
        double xOld,
        double fxNew,
        double fxOld,
        ErrorMetricType metric,
        ErrorBasisType basis)
    {
        double diff = basis == ErrorBasisType.VariableDifference
            ? Math.Abs(xNew - xOld)
            : Math.Abs(fxNew - fxOld);

        if (!double.IsFinite(diff))
            return null;

        if (metric == ErrorMetricType.Absolute)
            return diff;

        double denom = basis == ErrorBasisType.VariableDifference
            ? Math.Abs(xNew)
            : Math.Abs(fxNew);

        if (denom <= 1e-15 || !double.IsFinite(denom))
            return null;

        double relPercent = (diff / denom) * 100.0;
        return double.IsFinite(relPercent) ? relPercent : null;
    }
}

internal static class SecantResultExtensions
{
    public static SecantResult WithIterations(this SecantResult source, IEnumerable<SecantIteration> items)
    {
        var copy = new SecantResult
        {
            Root = source.Root,
            FinalError = source.FinalError,
            IterationsExecuted = source.IterationsExecuted,
            Converged = source.Converged,
            StatusMessage = source.StatusMessage
        };
        copy.Iterations.AddRange(items);
        return copy;
    }
}