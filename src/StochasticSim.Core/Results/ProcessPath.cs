namespace StochasticSim.Core.Results;

/// <summary>Result container for stochastic process simulations.</summary>
public sealed class ProcessPath
{
    public required string ProcessName { get; init; }
    /// <summary>Time points at which the process was sampled.</summary>
    public required double[] TimeSteps { get; init; }
    /// <summary>Values of the process at each time point. Dimensions: [TimeSteps.Length][d].</summary>
    public required double[][] Values { get; init; }
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int? Seed { get; init; }
    public TimeSpan Elapsed { get; init; }
}
