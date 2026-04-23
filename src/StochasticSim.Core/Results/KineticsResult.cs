namespace StochasticSim.Core.Results;

/// <summary>
/// A single time-point snapshot of a kinetics trajectory.
/// Captures the system state (species copy numbers) at time T.
/// </summary>
public readonly record struct TrajectoryPoint(double Time, int[] State);

/// <summary>Result container for SSA trajectory simulations.</summary>
public sealed class KineticsResult
{
    public required string StrategyName { get; init; }
    public required string SystemName { get; init; }
    public required TrajectoryPoint[] Trajectory { get; init; }
    public required double TMax { get; init; }
    public required int[] FinalState { get; init; }
    public int TotalReactionsFired { get; init; }
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int? Seed { get; init; }
    public TimeSpan Elapsed { get; init; }
}
