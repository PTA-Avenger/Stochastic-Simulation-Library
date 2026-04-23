using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Mcmc.MetropolisHastings;

public sealed class MetropolisHastingsStrategy : IMcmcSampler
{
    public string Name => "Metropolis-Hastings";

    /// <summary>Standard deviation of the Gaussian proposal distribution.</summary>
    public double ProposalStdDev { get; set; } = 0.5;

    public McmcResult Sample(Func<double[], double> logTargetDensity, double[] initialState, int iterations, int burnIn = 1000, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        int d = initialState.Length;
        double[] current = (double[])initialState.Clone();
        double currentLogP = logTargetDensity(current);
        
        var chain = new List<double[]>();
        int accepted = 0;

        for (int i = 0; i < iterations; i++)
        {
            // 1. Propose new state x' ~ N(x, σ^2)
            double[] proposal = new double[d];
            for (int k = 0; k < d; k++)
            {
                proposal[k] = current[k] + Normal.Sample(random, 0, ProposalStdDev);
            }

            double proposalLogP = logTargetDensity(proposal);

            // 2. Acceptance ratio alpha = min(1, P(x')/P(x)) => log(alpha) = min(0, logP(x') - logP(x))
            double logAlpha = proposalLogP - currentLogP;
            
            if (Math.Log(random.NextDouble()) < logAlpha)
            {
                current = proposal;
                currentLogP = proposalLogP;
                if (i >= burnIn) accepted++;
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
            AcceptanceRate = (double)accepted / (iterations - burnIn),
            BurnIn = burnIn,
            Seed = seed,
            Elapsed = sw.Elapsed
            // EffectiveSampleSize would require auto-correlation calculation (omitted for brevity)
        };
    }
}
