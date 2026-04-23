using StochasticSim.Core.Results;

namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Strategy interface for all Stochastic Simulation Algorithms (SSA):
/// Gillespie Direct, FRM, NRM, Tau-Leaping, ssSSA, and Hybrid.
/// </summary>
public interface IKineticsStrategy
{
    string Name { get; }

    /// <summary>
    /// Simulates a single stochastic trajectory of the reaction system from
    /// <paramref name="initialState"/> until simulation time reaches <paramref name="tMax"/>.
    /// </summary>
    /// <param name="system">The reaction network definition.</param>
    /// <param name="initialState">Copy numbers of each species at t=0.</param>
    /// <param name="tMax">Simulation end time (in the same units as reaction rates).</param>
    /// <param name="seed">Optional RNG seed for reproducibility.</param>
    KineticsResult Simulate(IReactionSystem system, int[] initialState, double tMax, int? seed = null);
}
