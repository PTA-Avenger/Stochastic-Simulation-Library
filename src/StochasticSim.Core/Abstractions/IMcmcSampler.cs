using StochasticSim.Core.Results;

namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Strategy interface for Markov Chain Monte Carlo (MCMC) samplers.
/// Accepts an arbitrary log-unnormalized target density so the sampler
/// works for any distribution without needing a normalizing constant.
/// </summary>
public interface IMcmcSampler
{
    string Name { get; }

    /// <summary>
    /// Runs the Markov chain and returns post-burn-in samples.
    /// </summary>
    /// <param name="logTargetDensity">
    /// Log of the unnormalized target density log p*(x).
    /// Only differences matter — normalization constant is not needed.
    /// </param>
    /// <param name="initialState">Starting point of the Markov chain (length = d).</param>
    /// <param name="iterations">Total number of MCMC steps (including burn-in).</param>
    /// <param name="burnIn">Number of initial samples to discard.</param>
    /// <param name="seed">Optional RNG seed for reproducibility.</param>
    McmcResult Sample(
        Func<double[], double> logTargetDensity,
        double[] initialState,
        int iterations,
        int burnIn = 1000,
        int? seed = null);
}
