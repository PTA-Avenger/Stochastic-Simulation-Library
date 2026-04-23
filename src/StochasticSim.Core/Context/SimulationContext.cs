using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using System.Diagnostics;

namespace StochasticSim.Core.Context;

public sealed class SimulationContext
{
    private ISimulationStrategy _strategy;

    public string CurrentStrategyName => _strategy.Name;

    public SimulationContext(ISimulationStrategy initialStrategy)
    {
        _strategy = initialStrategy ?? throw new ArgumentNullException(nameof(initialStrategy));
    }

    public void SetStrategy(ISimulationStrategy strategy)
    {
        _strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
    }

    public SimulationResult Run(IDistribution distribution, int iterations, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var samples = _strategy.SampleBatch(distribution, iterations, seed);
        sw.Stop();

        return new SimulationResult
        {
            StrategyName = _strategy.Name,
            DistributionName = distribution.Name,
            Samples = samples,
            Stats = DescriptiveStats.Compute(samples),
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
