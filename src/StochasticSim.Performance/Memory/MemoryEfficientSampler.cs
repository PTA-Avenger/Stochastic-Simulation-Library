using System.Buffers;
using StochasticSim.Core.Abstractions;

namespace StochasticSim.Performance.Memory;

public static class MemoryEfficientSampler
{
    private static readonly ArrayPool<double> Pool = ArrayPool<double>.Shared;

    /// <summary>
    /// Samples a batch using rented memory from the ArrayPool.
    /// Executes the provided action with the samples, then returns the memory.
    /// This minimizes GC pressure for large simulations.
    /// </summary>
    public static void SampleWithPool(
        ISimulationStrategy strategy, 
        IDistribution distribution, 
        int count, 
        Action<Span<double>> action, 
        int? seed = null)
    {
        double[] buffer = Pool.Rent(count);
        try
        {
            var span = buffer.AsSpan(0, count);
            strategy.SampleBatch(distribution, span, seed);
            action(span);
        }
        finally
        {
            Pool.Return(buffer);
        }
    }
}
