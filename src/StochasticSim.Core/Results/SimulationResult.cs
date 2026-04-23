namespace StochasticSim.Core.Results;

/// <summary>Result container for sampling-based simulations (MC, LHS, QMC).</summary>
public sealed class SimulationResult
{
    public required string StrategyName { get; init; }
    public required string DistributionName { get; init; }
    public required double[] Samples { get; init; }
    public required DescriptiveStats Stats { get; init; }
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int? Seed { get; init; }
    public TimeSpan Elapsed { get; init; }
}
