using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Kinetics.Hybrid;

public sealed class HybridStochasticDeterministicStrategy : IKineticsStrategy
{
    public string Name => "Hybrid Stochastic-Deterministic";

    /// <summary>Threshold population below which a species is treated stochastically.</summary>
    public int CriticalPopulation { get; set; } = 100;

    /// <summary>Fixed time step for deterministic ODE integration.</summary>
    public double Dt { get; set; } = 0.01;

    public KineticsResult Simulate(IReactionSystem system, int[] initialState, double tMax, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        double t = 0;
        double[] state = initialState.Select(x => (double)x).ToArray();
        var trajectory = new List<TrajectoryPoint> { new TrajectoryPoint(t, initialState) };
        int reactionsFired = 0;

        while (t < tMax)
        {
            var propensities = system.Propensities(state.Select(x => (int)x).ToArray());
            
            // 1. Determine which reactions are "fast" vs "slow" based on species population
            // For simplicity, we define a reaction as "slow" if any species it affects is below threshold.
            // Or just treat ALL reactions as having a stochastic and deterministic component.
            // Pure hybrid: Propensities for reactions involving high-count species -> deterministic rate.
            
            double[] drift = new double[system.SpeciesCount];
            double a0Slow = 0;
            List<int> slowIndices = new();

            for (int mu = 0; mu < system.ReactionCount; mu++)
            {
                bool isSlow = false;
                var participants = system.StoichiometryMatrix[mu];
                for (int i = 0; i < participants.Length; i++)
                {
                    if (participants[i] != 0 && state[i] < CriticalPopulation)
                    {
                        isSlow = true; 
                        break;
                    }
                }

                if (isSlow)
                {
                    a0Slow += propensities[mu];
                    slowIndices.Add(mu);
                }
                else
                {
                    // Deterministic part: dX/dt = sum(S_mu * a_mu)
                    for (int i = 0; i < system.SpeciesCount; i++)
                    {
                        drift[i] += system.StoichiometryMatrix[mu][i] * propensities[mu];
                    }
                }
            }

            // 2. Sample next slow reaction time
            double tau = a0Slow > 0 ? -Math.Log(random.NextDouble()) / a0Slow : double.PositiveInfinity;
            
            // 3. Integrate deterministic part until min(tau, Dt, tMax-t)
            double step = Math.Min(Math.Min(tau, Dt), tMax - t);
            
            for (int i = 0; i < system.SpeciesCount; i++)
            {
                state[i] += drift[i] * step;
                if (state[i] < 0) state[i] = 0;
            }
            
            t += step;

            // 4. If we reached the slow reaction time, fire it
            if (step >= tau && double.IsFinite(tau))
            {
                double u = random.NextDouble() * a0Slow;
                double sum = 0;
                int selectedMu = -1;
                foreach (var idx in slowIndices)
                {
                    sum += propensities[idx];
                    if (u <= sum)
                    {
                        selectedMu = idx;
                        break;
                    }
                }

                if (selectedMu != -1)
                {
                    var change = system.StoichiometryMatrix[selectedMu];
                    for (int i = 0; i < system.SpeciesCount; i++)
                    {
                        state[i] += change[i];
                        if (state[i] < 0) state[i] = 0;
                    }
                    reactionsFired++;
                }
            }

            trajectory.Add(new TrajectoryPoint(t, state.Select(x => (int)x).ToArray()));
        }

        sw.Stop();
        return new KineticsResult
        {
            StrategyName = Name,
            SystemName = "Generic Reaction System",
            Trajectory = trajectory.ToArray(),
            TMax = tMax,
            FinalState = state.Select(x => (int)x).ToArray(),
            TotalReactionsFired = reactionsFired,
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
