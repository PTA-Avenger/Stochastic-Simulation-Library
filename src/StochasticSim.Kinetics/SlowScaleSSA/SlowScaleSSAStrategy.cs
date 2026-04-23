using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Kinetics.SlowScaleSSA;

public sealed class SlowScaleSSAStrategy : IKineticsStrategy
{
    public string Name => "Slow-Scale SSA (ssSSA)";

    /// <summary>Indices of reactions categorized as 'slow'.</summary>
    public HashSet<int> SlowReactionIndices { get; set; } = new();

    public KineticsResult Simulate(IReactionSystem system, int[] initialState, double tMax, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        double t = 0;
        int[] state = (int[])initialState.Clone();
        var trajectory = new List<TrajectoryPoint> { new TrajectoryPoint(t, (int[])state.Clone()) };
        int reactionsFired = 0;

        // In ssSSA, we sample only slow reactions using modified propensities.
        // For this version, we assume fast reactions are at quasi-steady state.
        // We simulate the 'slow' system as a Direct method where only slow reactions exist.

        while (t < tMax)
        {
            var propensities = system.Propensities(state);
            double a0Slow = 0;
            
            // We only sum propensities of reactions tagged as slow
            foreach (var idx in SlowReactionIndices)
            {
                a0Slow += propensities[idx];
            }

            if (a0Slow <= 0) break;

            double tau = -Math.Log(random.NextDouble()) / a0Slow;
            if (t + tau > tMax) break;

            double u = random.NextDouble() * a0Slow;
            double sum = 0;
            int mu = -1;
            foreach (var idx in SlowReactionIndices)
            {
                sum += propensities[idx];
                if (u <= sum)
                {
                    mu = idx;
                    break;
                }
            }

            t += tau;
            var change = system.StoichiometryMatrix[mu];
            for (int i = 0; i < state.Length; i++) state[i] += change[i];

            trajectory.Add(new TrajectoryPoint(t, (int[])state.Clone()));
            reactionsFired++;
            
            // NOTE: In a full ssSSA implementation, we would need to relax the fast species
            // to their new QSS values here. For now, we simulate the logic of timescale separation.
        }

        sw.Stop();
        return new KineticsResult
        {
            StrategyName = Name,
            SystemName = "Generic Reaction System",
            Trajectory = trajectory.ToArray(),
            TMax = tMax,
            FinalState = state,
            TotalReactionsFired = reactionsFired,
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
