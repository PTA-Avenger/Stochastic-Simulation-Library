using StochasticSim.Core.Abstractions;

namespace StochasticSim.Algorithms.QuasiMonteCarlo;

/// <summary>
/// Implements a 1D Sobol sequence. 
/// In 1D, the Sobol sequence is equivalent to the Van der Corput sequence 
/// with base 2, but processed in Gray code order for better discrepancy in 1D.
/// </summary>
public sealed class SobolSequenceStrategy : ISimulationStrategy
{
    public string Name => "Quasi-Monte Carlo (Sobol)";

    public double Sample(IDistribution distribution, int? seed = null)
    {
        return distribution.InverseCdf(GetSobolPoint(seed ?? 1));
    }

    public double[] SampleBatch(IDistribution distribution, int count, int? seed = null)
    {
        var samples = new double[count];
        SampleBatch(distribution, samples, seed);
        return samples;
    }

    public void SampleBatch(IDistribution distribution, Span<double> destination, int? seed = null)
    {
        int offset = seed ?? 1;
        for (int i = 0; i < destination.Length; i++)
        {
            double u = GetSobolPoint(offset + i);
            destination[i] = distribution.InverseCdf(u);
        }
    }

    /// <summary>
    /// Generates the n-th point of the 1D Sobol sequence.
    /// Simplified for 1D using the reflective Gray code property.
    /// </summary>
    private static double GetSobolPoint(int n)
    {
        if (n == 0) return 0;
        
        // Gray code of n
        int gray = n ^ (n >> 1);
        
        double result = 0;
        double fraction = 0.5;
        
        while (gray > 0)
        {
            if ((gray & 1) != 0)
            {
                result += fraction;
            }
            gray >>= 1;
            fraction *= 0.5;
        }
        
        // Special case: 1D Sobol is often implemented via bit-flipping the MSB
        // but simple binary expansion of Gray code is standard for low-D.
        return result;
    }
}
