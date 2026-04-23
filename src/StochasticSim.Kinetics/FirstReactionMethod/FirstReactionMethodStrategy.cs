using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Kinetics.FirstReactionMethod;

public sealed class FirstReactionMethodStrategy : IKineticsStrategy
{
    public string Name => "First Reaction Method";

    public KineticsResult Simulate(IReactionSystem system, int[] initialState, double tMax, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        double t = 0;
        int[] state = (int[])initialState.Clone();
        var trajectory = new List<TrajectoryPoint> { new TrajectoryPoint(t, (int[])state.Clone()) };
        int reactionsFired = 0;

        while (t < tMax)
        {
            var propensities = system.Propensities(state);
            int mu = -1;
            double minTau = double.PositiveInfinity;

            for (int i = 0; i < propensities.Length; i++)
            {
                if (propensities[i] > 0)
                {
                    double tau_i = -Math.Log(random.NextDouble()) / propensities[i];
                    if (tau_i < minTau)
                    {
                        minTau = tau_i;
                        mu = i;
                    }
                }
            }

            if (mu == -1 || t + minTau > tMax) break;

            t += minTau;
            var change = system.StoichiometryMatrix[mu];
            for (int i = 0; i < state.Length; i++)
            {
                state[i] += change[i];
            }

            trajectory.Add(new TrajectoryPoint(t, (int[])state.Clone()));
            reactionsFired++;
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
