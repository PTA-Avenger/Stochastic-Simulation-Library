using StochasticSim.Core.Abstractions;
using MathNet.Numerics.Random;

namespace StochasticSim.Algorithms.MonteCarlo;

public sealed class MonteCarloStrategy : ISimulationStrategy
{
    public string Name => "Monte Carlo";

    public double Sample(IDistribution distribution, int? seed = null)
    {
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        return distribution.InverseCdf(random.NextDouble());
    }

    public double[] SampleBatch(IDistribution distribution, int count, int? seed = null)
    {
        var samples = new double[count];
        SampleBatch(distribution, samples, seed);
        return samples;
    }

    public void SampleBatch(IDistribution distribution, Span<double> destination, int? seed = null)
    {
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        for (int i = 0; i < destination.Length; i++)
        {
            destination[i] = distribution.InverseCdf(random.NextDouble());
        }
    }
}
