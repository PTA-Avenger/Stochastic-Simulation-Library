using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Kinetics.TauLeaping;

public sealed class TauLeapingStrategy : IKineticsStrategy
{
    public string Name => "Tau-Leaping (Poisson Approximation)";

    public double Tau { get; set; } = 0.01; // Step size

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
            double deltaT = Math.Min(Tau, tMax - t);
            
            bool recoveryNeeded = false;
            int[] nextState = (int[])state.Clone();

            for (int mu = 0; mu < system.ReactionCount; mu++)
            {
                double a = propensities[mu];
                if (a > 0)
                {
                    int k = Poisson.Sample(random, a * deltaT);
                    reactionsFired += k;
                    
                    var change = system.StoichiometryMatrix[mu];
                    for (int i = 0; i < nextState.Length; i++)
                    {
                        nextState[i] += k * change[i];
                        if (nextState[i] < 0) recoveryNeeded = true;
                    }
                }
            }

            if (recoveryNeeded)
            {
                // Simple recovery: halve tau or just fall back to Direct for one step
                // Here we just don't apply and retry with smaller tau
                Tau /= 2.0;
                if (Tau < 1e-6) break; // Avoid infinite loop
                continue;
            }

            t += deltaT;
            state = nextState;
            trajectory.Add(new TrajectoryPoint(t, (int[])state.Clone()));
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
