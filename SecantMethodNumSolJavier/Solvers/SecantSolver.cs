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
        ErrorMetricType errorMetric)
    {
        if (!double.IsFinite(x1) || !double.IsFinite(x2)
            || Math.Abs(x1) > MaxInitialGuessAbs || Math.Abs(x2) > MaxInitialGuessAbs)
        {
            throw new ArgumentOutOfRangeException(
                nameof(x1),
                $"Initial guesses x1 and x2 must be finite and within [{-MaxInitialGuessAbs}, {MaxInitialGuessAbs}] to avoid extreme secant slopes.");
        }

        if (!double.IsFinite(eaTolerance) || eaTolerance < 0)
            throw new ArgumentOutOfRangeException(nameof(eaTolerance), "Error tolerance (Ea) cannot be negative.");

        if (maxIterations.HasValue && maxIterations.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxIterations), "Number of iterations (k) must be greater than 0.");

        int iterationLimit = maxIterations ?? SafetyMaxIterations;
        bool hasExplicitLimit = maxIterations.HasValue;

        var evaluator = new ExpressionEvaluator(fxExpression);
        var iterations = new List<SecantIteration>();

        double currX1 = x1;
        double currX2 = x2;
        double currentError = double.PositiveInfinity;
        bool converged = false;
        bool stalledWithoutRoot = false;

        string status = hasExplicitLimit
            ? $"Stopped after {iterationLimit} iteration(s) without meeting Ea tolerance."
            : $"Reached safety limit ({SafetyMaxIterations} iterations) without meeting Ea tolerance.";

        for (int i = 1; i <= iterationLimit; i++)
        {
            double fx1 = evaluator.Evaluate(currX1);
            double fx2 = evaluator.Evaluate(currX2);

            double denominator = fx1 - fx2;
            if (Math.Abs(denominator) < 1e-15)
            {
                throw new DivideByZeroException(
                    $"Secant division by zero at iteration {i}: f(x1) - f(x2) = 0.");
            }

            double xNew = currX2 - (fx2 * (currX1 - currX2)) / denominator;

            if (double.IsNaN(xNew) || double.IsInfinity(xNew))
                throw new ArithmeticException($"Iteration {i} produced a non-finite value.");

            if (Math.Abs(xNew) > MaxCoordinateAbs || Math.Abs(xNew - currX2) > MaxStepAbs)
            {
                throw new ArithmeticException(
                    $"Secant method diverged or took an out-of-range jump at iteration {i} (xnew = {xNew:G6}). Try closer initial guesses.");
            }

            double fxNew = evaluator.Evaluate(xNew);

            currentError = errorMetric == ErrorMetricType.Absolute
                ? Math.Abs(fxNew - fx2)
                : (Math.Abs(xNew) > 1e-15 ? Math.Abs((xNew - currX2) / xNew) * 100.0 : Math.Abs(fxNew - fx2));

            bool errorConditionMet = currentError <= eaTolerance;
            bool nearZeroFunction = Math.Abs(fxNew) <= ResidualTolerance;
            bool meetsTolerance = errorConditionMet && nearZeroFunction;

            iterations.Add(new SecantIteration
            {
                Iteration = i,
                X1 = currX1,
                X2 = currX2,
                XNew = xNew,
                Fx1 = fx1,
                Fx2 = fx2,
                FxNew = fxNew,
                Error = currentError,
                MeetsTolerance = meetsTolerance
            });

            currX1 = currX2;
            currX2 = xNew;

            if (meetsTolerance)
            {
                converged = true;
                status = $"Converged in {i} iteration(s) (Ea <= {eaTolerance}).";
                break;
            }

            // Detect false convergence where Ea appears satisfied but f(xnew) is far from zero
            if (errorConditionMet && !nearZeroFunction)
            {
                stalledWithoutRoot = true;
                status = $"Error met Ea tolerance at iteration {i}, but f(xnew) = {fxNew:G6} is not near 0 (possible out-of-range stall).";
                break;
            }
        }

        return new SecantResult
        {
            Root = currX2,
            FinalError = double.IsInfinity(currentError) ? 0.0 : currentError,
            IterationsExecuted = iterations.Count,
            Converged = converged && !stalledWithoutRoot,
            StatusMessage = status
        }.WithIterations(iterations);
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