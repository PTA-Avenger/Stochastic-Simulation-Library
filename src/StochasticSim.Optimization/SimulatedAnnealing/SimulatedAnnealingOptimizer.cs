using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Optimization.SimulatedAnnealing;

public sealed class SimulatedAnnealingOptimizer : IOptimizer
{
    public string Name => "Simulated Annealing";

    public double InitialTemperature { get; set; } = 100.0;
    public double CoolingRate { get; set; } = 0.99;
    public double StepSize { get; set; } = 1.0;

    public OptimizationResult Optimize(Func<double[], double> objective, double[] lowerBounds, double[] upperBounds, OptimizerOptions options)
    {
        var sw = Stopwatch.StartNew();
        var random = options.Seed.HasValue ? new MersenneTwister(options.Seed.Value) : new MersenneTwister();
        
        int d = lowerBounds.Length;
        double[] current = new double[d];
        // Initialize at mid-point or random
        for (int i = 0; i < d; i++) current[i] = lowerBounds[i] + (upperBounds[i] - lowerBounds[i]) * random.NextDouble();
        
        double currentFitness = objective(current);
        double[] best = (double[])current.Clone();
        double bestFitness = currentFitness;
        
        double T = InitialTemperature;
        var history = new List<double> { bestFitness };

        for (int i = 0; i < options.MaxIterations; i++)
        {
            // 1. Propose neighbor
            double[] proposal = new double[d];
            for (int k = 0; k < d; k++)
            {
                proposal[k] = current[k] + Normal.Sample(random, 0, StepSize * (T / InitialTemperature));
                // Clamp to bounds
                proposal[k] = Math.Clamp(proposal[k], lowerBounds[k], upperBounds[k]);
            }

            double proposalFitness = objective(proposal);

            // 2. Acceptance probability
            double delta = proposalFitness - currentFitness;
            if (delta < 0 || random.NextDouble() < Math.Exp(-delta / T))
            {
                current = proposal;
                currentFitness = proposalFitness;
                
                if (currentFitness < bestFitness)
                {
                    best = (double[])current.Clone();
                    bestFitness = currentFitness;
                }
            }

            // 3. Cool down
            T *= CoolingRate;
            history.Add(bestFitness);

            if (T < 1e-10) break;
        }

        sw.Stop();
        return new OptimizationResult
        {
            OptimizerName = Name,
            BestSolution = best,
            BestFitness = bestFitness,
            FitnessHistory = history.ToArray(),
            IterationsPerformed = history.Count - 1,
            Seed = options.Seed,
            Elapsed = sw.Elapsed
        };
    }
}
