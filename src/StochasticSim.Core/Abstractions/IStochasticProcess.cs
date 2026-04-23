using StochasticSim.Core.Results;

namespace StochasticSim.Core.Abstractions;

/// <summary>
/// Strategy interface for continuous-time stochastic processes
/// (Euler-Maruyama SDE solver, Random Walk).
/// </summary>
public interface IStochasticProcess
{
    string Name { get; }

    /// <summary>Simulates a single path over the time grid defined in <paramref name="parameters"/>.</summary>
    ProcessPath Simulate(ProcessParameters parameters, int? seed = null);
}

/// <summary>
/// Common parameters for stochastic process simulation.
/// Specific processes may extend or ignore fields.
/// </summary>
public record ProcessParameters(
    double X0,                       // Initial value (or vector component 0)
    double T,                        // End time
    int Steps,                       // Number of discrete time steps
    int Dimensions = 1,              // For multi-dimensional processes
    double Drift = 0.0,              // μ — drift coefficient (EM method)
    double Diffusion = 1.0,          // σ — diffusion coefficient (EM method)
    string ProcessType = "GBM");     // Named preset: GBM | OU | CIR | Simple | Levy
