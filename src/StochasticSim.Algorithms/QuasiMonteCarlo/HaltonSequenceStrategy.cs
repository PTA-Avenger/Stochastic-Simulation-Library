using StochasticSim.Core.Abstractions;

namespace StochasticSim.Algorithms.QuasiMonteCarlo;

/// <summary>
/// Implements a 1D Halton sequence using base 2.
/// </summary>
public sealed class HaltonSequenceStrategy : ISimulationStrategy
{
    public string Name => "Quasi-Monte Carlo (Halton)";

    public double Sample(IDistribution distribution, int? seed = null)
    {
        // Halton is a sequence. Single sample uses the first element.
        return distribution.InverseCdf(VanDerCorput(1, 2));
    }

    public double[] SampleBatch(IDistribution distribution, int count, int? seed = null)
    {
        var samples = new double[count];
        SampleBatch(distribution, samples, seed);
        return samples;
    }

    public void SampleBatch(IDistribution distribution, Span<double> destination, int? seed = null)
    {
        // We use seed as an offset into the sequence if provided.
        int offset = seed ?? 1;
        for (int i = 0; i < destination.Length; i++)
        {
            double u = VanDerCorput(offset + i, 2);
            destination[i] = distribution.InverseCdf(u);
        }
    }

    private static double VanDerCorput(int n, int @base)
    {
        double q = 0;
        double bk = 1.0 / @base;
        while (n > 0)
        {
            q += (n % @base) * bk;
            n /= @base;
            bk /= @base;
        }
        return q;
    }
}
