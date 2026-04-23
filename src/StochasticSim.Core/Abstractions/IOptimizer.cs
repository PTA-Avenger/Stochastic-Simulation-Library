using StochasticSim.Core.Results;

namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Strategy interface for stochastic optimization algorithms
/// (Simulated Annealing, Genetic Algorithms).
/// </summary>
public interface IOptimizer
{
    string Name { get; }

    /// <summary>
    /// Minimizes <paramref name="objective"/> over the box-constrained domain
    /// defined by <paramref name="lowerBounds"/> and <paramref name="upperBounds"/>.
    /// </summary>
    /// <param name="objective">Scalar objective function to minimize.</param>
    /// <param name="lowerBounds">Per-dimension lower bounds (length = d).</param>
    /// <param name="upperBounds">Per-dimension upper bounds (length = d).</param>
    /// <param name="options">Algorithm-specific hyperparameters.</param>
    OptimizationResult Optimize(
        Func<double[], double> objective,
        double[] lowerBounds,
        double[] upperBounds,
        OptimizerOptions options);
}

/// <summary>Hyperparameters common to all optimizers.</summary>
public record OptimizerOptions(
    int MaxIterations = 10_000,
    int? Seed = null,
    double Tolerance = 1e-8);
