using StochasticSim.Core.Abstractions;
using MathNet.Numerics.Random;

namespace StochasticSim.Algorithms.LatinHypercube;

public sealed class LatinHypercubeStrategy : ISimulationStrategy
{
    public string Name => "Latin Hypercube";

    public double Sample(IDistribution distribution, int? seed = null)
    {
        // LHS is intrinsically a batch method. Single sample degrades to MC.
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
        int n = destination.Length;
        if (n == 0) return;

        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        // 1. Generate stratified points
        for (int i = 0; i < n; i++)
        {
            double uniformInStratum = (i + random.NextDouble()) / n;
            destination[i] = uniformInStratum;
        }

        // 2. Fisher-Yates Shuffle
        for (int i = n - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (destination[i], destination[j]) = (destination[j], destination[i]);
        }

        // 3. Map to distribution
        for (int i = 0; i < n; i++)
        {
            destination[i] = distribution.InverseCdf(destination[i]);
        }
    }
}
