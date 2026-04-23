using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Mcmc.Gibbs;

public sealed class GibbsSamplerStrategy : IMcmcSampler
{
    public string Name => "Gibbs Sampler";

    /// <summary>
    /// User provides conditional samplers for each dimension.
    /// Func[dimensionIndex, currentFullState, nextValueForThatDimension]
    /// </summary>
    public Func<int, double[], double>? ConditionalSampler { get; set; }

    public McmcResult Sample(Func<double[], double> logTargetDensity, double[] initialState, int iterations, int burnIn = 1000, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        int d = initialState.Length;
        double[] current = (double[])initialState.Clone();
        var chain = new List<double[]>();

        if (ConditionalSampler == null)
            throw new InvalidOperationException("ConditionalSampler must be set before calling Sample.");

        for (int i = 0; i < iterations; i++)
        {
            for (int k = 0; k < d; k++)
            {
                current[k] = ConditionalSampler(k, current);
            }

            if (i >= burnIn)
            {
                chain.Add((double[])current.Clone());
            }
        }

        sw.Stop();
        return new McmcResult
        {
            SamplerName = Name,
            Chain = chain.ToArray(),
            AcceptanceRate = 1.0, // Gibbs always accepts
            BurnIn = burnIn,
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }

    /// <summary>
    /// Built-in demo: Creates a Gibbs sampler for a Multivariate Normal distribution.
    /// </summary>
    public static GibbsSamplerStrategy CreateMultivariateNormalDemo(Vector<double> mean, Matrix<double> precisionMatrix, int? seed = null)
    {
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        return new GibbsSamplerStrategy
        {
            ConditionalSampler = (k, state) =>
            {
                // For MVN, using the precision matrix (Lambda = Sigma^-1) makes conditionals easy:
                // x_i | x_-i ~ N( mu_i - Sum_{j != i} (Lambda_ij / Lambda_ii) * (x_j - mu_j), 1 / Lambda_ii )
                
                double sum = 0;
                for (int j = 0; j < mean.Count; j++)
                {
                    if (j == k) continue;
                    sum += precisionMatrix[k, j] * (state[j] - mean[j]);
                }

                double condMean = mean[k] - (sum / precisionMatrix[k, k]);
                double condStdDev = Math.Sqrt(1.0 / precisionMatrix[k, k]);

                return Normal.Sample(random, condMean, condStdDev);
            }
        };
    }
}
