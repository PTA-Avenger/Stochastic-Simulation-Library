namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Represents a univariate probability distribution. All sampling strategies
/// use the Inverse CDF (quantile function) to map uniform random numbers to
/// samples from this distribution.
/// </summary>
public interface IDistribution
{
    string Name { get; }

    /// <summary>Maps a probability p ∈ (0,1) to the distribution's quantile.</summary>
    double InverseCdf(double probability);

    /// <summary>Probability density function evaluated at x.</summary>
    double Pdf(double x);

    double Mean { get; }
    double Variance { get; }
}
