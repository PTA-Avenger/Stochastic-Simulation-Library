using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Processes.RandomWalk;

public sealed class RandomWalkProcess : IStochasticProcess
{
    public string Name => "Random Walk";

    public ProcessPath Simulate(ProcessParameters parameters, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        int n = parameters.Steps;
        double[] t = new double[n + 1];
        double[][] values = new double[n + 1][];
        
        double current = parameters.X0;
        values[0] = new[] { current };
        t[0] = 0;

        for (int i = 1; i <= n; i++)
        {
            double step = 0;
            switch (parameters.ProcessType.ToUpper())
            {
                case "LEVY":
                    // Lévy walk using Cauchy as a simple fat-tailed proxy
                    step = Cauchy.Sample(random, 0, parameters.Diffusion);
                    break;
                case "BIASED":
                    // Prob of +1 is (0.5 + drift)
                    double p = Math.Clamp(0.5 + parameters.Drift, 0, 1);
                    step = (random.NextDouble() < p) ? 1.0 : -1.0;
                    step *= parameters.Diffusion;
                    break;
                default: // Simple 1D symmetric walk
                    step = (random.NextDouble() < 0.5) ? 1.0 : -1.0;
                    step *= parameters.Diffusion;
                    break;
            }

            current += step;
            t[i] = i; // Discrete steps
            values[i] = new[] { current };
        }

        sw.Stop();
        return new ProcessPath
        {
            ProcessName = $"{Name} ({parameters.ProcessType})",
            TimeSteps = t,
            Values = values,
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
