namespace SecantMethodNumSolJavier.Models;

public sealed class SecantIteration
{
    public int Iteration { get; init; } // 0-based (k = 0, 1, 2, ...)
    public double X1 { get; init; }
    public double X2 { get; init; }
    public double XNew { get; init; }
    public double Fx1 { get; init; }
    public double Fx2 { get; init; }
    public double FxNew { get; init; }
    public double? Error { get; init; } // Null at k = 0 (no prior iteration)
    public bool MeetsTolerance { get; init; }
}