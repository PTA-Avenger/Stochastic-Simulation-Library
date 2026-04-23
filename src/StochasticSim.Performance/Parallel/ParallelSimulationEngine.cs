using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using System.Diagnostics;

namespace StochasticSim.Performance.Parallel;

public sealed class ParallelSimulationEngine
{
    public SimulationResult RunParallel(
        ISimulationStrategy strategy,
        IDistribution distribution,
        int totalSamples,
        int degreeOfParallelism = -1,
        int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        double[] results = new double[totalSamples];
        
        int dop = degreeOfParallelism == -1 ? Environment.ProcessorCount : degreeOfParallelism;
        int chunkSize = totalSamples / dop;

        System.Threading.Tasks.Parallel.For(0, dop, i =>
        {
            int start = i * chunkSize;
            int end = (i == dop - 1) ? totalSamples : (i + 1) * chunkSize;
            int count = end - start;
            
            // Give each thread a unique but deterministic seed if provided
            int? threadSeed = seed.HasValue ? seed.Value + i : null;
            
            strategy.SampleBatch(distribution, results.AsSpan(start, count), threadSeed);
        });

        sw.Stop();
        return new SimulationResult
        {
            StrategyName = $"{strategy.Name} (Parallel)",
            DistributionName = distribution.Name,
            Samples = results,
            Stats = DescriptiveStats.Compute(results),
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
