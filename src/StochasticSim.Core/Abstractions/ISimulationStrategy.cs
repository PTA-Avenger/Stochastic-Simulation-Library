namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Strategy interface for all sampling-based simulation algorithms
/// (Monte Carlo, Latin Hypercube, Halton, Sobol).
/// </summary>
public interface ISimulationStrategy
{
    string Name { get; }

    /// <summary>Draws a single sample from the given distribution.</summary>
    double Sample(IDistribution distribution, int? seed = null);

    /// <summary>Draws <paramref name="count"/> samples and returns them as a new array.</summary>
    double[] SampleBatch(IDistribution distribution, int count, int? seed = null);

    /// <summary>
    /// Draws samples directly into <paramref name="destination"/> — zero heap allocation.
    /// The caller is responsible for allocating the span.
    /// </summary>
    void SampleBatch(IDistribution distribution, Span<double> destination, int? seed = null);
}
