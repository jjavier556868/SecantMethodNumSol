namespace SecantMethodNumSolJavier.Models;

public sealed class SecantIteration
{
    public int Iteration { get; init; }
    public double X1 { get; init; }
    public double X2 { get; init; }
    public double XNew { get; init; }
    public double Fx1 { get; init; }
    public double Fx2 { get; init; }
    public double FxNew { get; init; }
    public double Error { get; init; }
    public bool MeetsTolerance { get; init; }
}