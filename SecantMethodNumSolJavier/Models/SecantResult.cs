namespace SecantMethodNumSolJavier.Models;

public sealed class SecantResult
{
    public List<SecantIteration> Iterations { get; } = [];
    public double Root { get; init; }
    public double? FinalError { get; init; }
    public int IterationsExecuted { get; init; }
    public bool Converged { get; init; }
    public string StatusMessage { get; init; } = string.Empty;
}