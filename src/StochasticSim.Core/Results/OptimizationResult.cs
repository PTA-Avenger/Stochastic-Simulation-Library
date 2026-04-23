namespace StochasticSim.Core.Results;

/// <summary>Result container for stochastic optimization algorithms.</summary>
public sealed class OptimizationResult
{
    public required string OptimizerName { get; init; }
    /// <summary>Best set of parameters found.</summary>
    public required double[] BestSolution { get; init; }
    /// <summary>Value of the objective function at BestSolution.</summary>
    public double BestFitness { get; init; }
    /// <summary>History of the best fitness found over iterations/generations.</summary>
    public double[] FitnessHistory { get; init; } = Array.Empty<double>();
    public int IterationsPerformed { get; init; }
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int? Seed { get; init; }
    public TimeSpan Elapsed { get; init; }
}
