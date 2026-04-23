using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using System.Diagnostics;
using System.Collections.Concurrent;

namespace StochasticSim.Performance.Parallel;

public sealed class ParallelKineticsEngine
{
    public KineticsResult[] RunEnsemble(
        IKineticsStrategy strategy,
        IReactionSystem system,
        int[] initialState,
        double tMax,
        int trajectoryCount,
        int? baseSeed = null)
    {
        var results = new KineticsResult[trajectoryCount];

        System.Threading.Tasks.Parallel.For(0, trajectoryCount, i =>
        {
            int? threadSeed = baseSeed.HasValue ? baseSeed.Value + i : null;
            results[i] = strategy.Simulate(system, initialState, tMax, threadSeed);
        });

        return results;
    }
}
