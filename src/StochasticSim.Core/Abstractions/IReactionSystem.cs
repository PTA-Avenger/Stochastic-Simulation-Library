namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Models a biochemical or chemical reaction network for use with SSA algorithms.
/// Defines species populations, reaction propensity functions, and stoichiometry.
/// </summary>
public interface IReactionSystem
{
    /// <summary>Number of distinct molecular species in the system.</summary>
    int SpeciesCount { get; }

    /// <summary>Number of reactions in the network.</summary>
    int ReactionCount { get; }

    /// <summary>Human-readable labels for each species (for output/debug).</summary>
    string[] SpeciesNames { get; }

    /// <summary>Human-readable labels for each reaction.</summary>
    string[] ReactionNames { get; }

    /// <summary>
    /// Computes the propensity (a_μ) for each reaction given the current state x.
    /// Propensity is effectively the instantaneous rate of reaction μ.
    /// </summary>
    /// <param name="state">Current copy numbers of each species (length = SpeciesCount).</param>
    /// <returns>Array of propensities; length = ReactionCount.</returns>
    double[] Propensities(int[] state);

    /// <summary>
    /// Stoichiometry matrix S where S[μ][i] is the change in species i when reaction μ fires.
    /// Dimensions: [ReactionCount][SpeciesCount].
    /// </summary>
    int[][] StoichiometryMatrix { get; }
}
