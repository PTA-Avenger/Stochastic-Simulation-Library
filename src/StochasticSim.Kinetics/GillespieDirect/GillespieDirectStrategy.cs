using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Kinetics.GillespieDirect;

public sealed class GillespieDirectStrategy : IKineticsStrategy
{
    public string Name => "Gillespie Direct Method";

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
            double a0 = 0;
            foreach (var a in propensities) a0 += a;

            if (a0 <= 0) break; // State is absorbing

            // 1. Draw time to next reaction
            double u1 = random.NextDouble();
            double tau = -Math.Log(u1) / a0;
            
            if (t + tau > tMax) break;

            // 2. Select which reaction fires
            double u2 = random.NextDouble() * a0;
            double sum = 0;
            int mu = -1;
            for (int i = 0; i < propensities.Length; i++)
            {
                sum += propensities[i];
                if (u2 <= sum)
                {
                    mu = i;
                    break;
                }
            }

            // 3. Update state
            t += tau;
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
