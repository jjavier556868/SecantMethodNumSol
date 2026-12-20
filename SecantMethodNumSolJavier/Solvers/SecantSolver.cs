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
    private const double ExactRootTolerance = 1e-12;
    private const int OscillationWindow = 6;
    private const double MaxWanderingStepRatio = 1000.0;

    public SecantResult Solve(
        string fxExpression,
        double x1,
        double x2,
        double eaTolerance,
        int? maxIterations,
        ErrorMetricType errorMetric,
        ErrorBasisType errorBasis = ErrorBasisType.FunctionDifference,
        bool roundToDecimals = false,
        int decimals = 6)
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
        int safeDecimals = Math.Clamp(decimals, 0, 15);

        var evaluator = new ExpressionEvaluator(fxExpression);
        var iterations = new List<SecantIteration>();
        var recentSteps = new List<double>();
        var recentErrors = new List<double>();

        double currX1 = x1;
        double currX2 = x2;
        double? prevXNew = null;
        double? prevFxNew = null;
        double? currentError = null;
        bool converged = false;
        bool stalledWithoutRoot = false;
        bool nonConvergingDetected = false;

        string status = hasExplicitLimit
            ? $"Stopped after {iterationLimit} iteration(s) without meeting Ea tolerance."
            : $"Reached safety limit ({SafetyMaxIterations} iterations) without meeting Ea tolerance.";

        for (int k = 0; k < iterationLimit; k++)
        {
            double fx1 = evaluator.Evaluate(currX1);
            double fx2 = evaluator.Evaluate(currX2);

            if (roundToDecimals)
            {
                fx1 = RoundValue(fx1, safeDecimals);
                fx2 = RoundValue(fx2, safeDecimals);
            }

            double denominator = fx1 - fx2;
            if (Math.Abs(denominator) < 1e-15)
            {
                if (iterations.Count > 0 && Math.Abs(fx2) <= ExactRootTolerance)
                {
                    converged = true;
                    status = $"Root found after {iterations.Count} iteration(s): f(xnew) = 0.";
                    break;
                }

                throw new DivideByZeroException(
                    $"Secant division by zero at iteration k = {k}: f(x1) - f(x2) = 0.");
            }

            double xNew = currX2 - (fx2 * (currX1 - currX2)) / denominator;

            if (double.IsNaN(xNew) || double.IsInfinity(xNew))
                throw new ArithmeticException($"Iteration k = {k} produced a non-finite value.");

            if (roundToDecimals)
                xNew = RoundValue(xNew, safeDecimals);

            double step = xNew - currX2;
            double absStep = Math.Abs(step);

            if (Math.Abs(xNew) > MaxCoordinateAbs || absStep > MaxStepAbs)
            {
                throw new ArithmeticException(
                    $"Secant method diverged or took an out-of-range jump at iteration k = {k} (xnew = {xNew:G6}). Try closer initial guesses.");
            }

            double fxNew = evaluator.Evaluate(xNew);
            if (roundToDecimals)
                fxNew = RoundValue(fxNew, safeDecimals);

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

                recentSteps.Add(step);
                if (recentSteps.Count > OscillationWindow)
                    recentSteps.RemoveAt(0);

                if (stepError.HasValue && double.IsFinite(stepError.Value))
                {
                    recentErrors.Add(stepError.Value);
                    if (recentErrors.Count > OscillationWindow)
                        recentErrors.RemoveAt(0);
                }

                bool wanderingStep = errorBasis == ErrorBasisType.FunctionDifference
                    && eaTolerance > 0
                    && absStep > Math.Max(10.0, eaTolerance * MaxWanderingStepRatio);

                bool oscillating = IsOscillatingWithoutProgress(recentSteps, recentErrors, eaTolerance);

                if (wanderingStep || oscillating)
                {
                    nonConvergingDetected = true;
                    status = wanderingStep
                        ? $"Non-converging behavior at k = {k}: large step in x ({xNew:G6}) while using |y_new - y_old|."
                        : $"Non-converging oscillation detected around k = {k} (xnew = {xNew:G6}). Try closer initial guesses.";
                    meetsTolerance = false;
                }
                else
                {
                    meetsTolerance = errorConditionMet && nearZeroFunction;
                }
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

            if (nonConvergingDetected)
                break;

            if (meetsTolerance)
            {
                converged = true;
                status = $"Converged after {iterations.Count} iteration(s), at k = {k} (error <= {eaTolerance}).";
                break;
            }

            if (errorConditionMet && !nearZeroFunction)
            {
                stalledWithoutRoot = true;
                status = $"Error met Ea tolerance at iteration k = {k}, but f(xnew) = {fxNew:G6} is not near 0 (possible out-of-range stall).";
                break;
            }
        }

        return new SecantResult
        {
            Root = currX2,
            FinalError = currentError.HasValue && double.IsFinite(currentError.Value) ? currentError.Value : null,
            IterationsExecuted = iterations.Count,
            Converged = converged && !stalledWithoutRoot && !nonConvergingDetected,
            StatusMessage = status
        }.WithIterations(iterations);
    }

    private static double RoundValue(double value, int decimals)
    {
        if (!double.IsFinite(value))
            return value;

        return Math.Round(value, decimals, MidpointRounding.AwayFromZero);
    }

    private static bool IsOscillatingWithoutProgress(
        IReadOnlyList<double> recentSteps,
        IReadOnlyList<double> recentErrors,
        double eaTolerance)
    {
        if (recentSteps.Count < OscillationWindow || recentErrors.Count < OscillationWindow)
            return false;

        int signChanges = 0;
        for (int i = 1; i < recentSteps.Count; i++)
        {
            if (Math.Sign(recentSteps[i]) != 0 && Math.Sign(recentSteps[i - 1]) != 0
                && Math.Sign(recentSteps[i]) != Math.Sign(recentSteps[i - 1]))
            {
                signChanges++;
            }
        }

        bool notShrinking = recentErrors[^1] >= recentErrors[0] * 0.95;
        bool aboveTolerance = recentErrors[^1] > eaTolerance;

        return signChanges >= OscillationWindow - 2 && notShrinking && aboveTolerance;
    }

    private static double? ComputeError(
        double xNew,
        double xOld,
        double fxNew,
        double fxOld,
        ErrorMetricType errorMetric,
        ErrorBasisType errorBasis)
    {
        double yNew = fxNew;
        double yOld = fxOld;

        double diff = errorBasis == ErrorBasisType.VariableDifference
            ? Math.Abs(xNew - xOld)
            : Math.Abs(yNew - yOld);

        if (!double.IsFinite(diff))
            return null;

        if (errorMetric == ErrorMetricType.Absolute)
            return diff;

        double denom = errorBasis == ErrorBasisType.VariableDifference
            ? Math.Abs(xNew)
            : Math.Abs(yNew);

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