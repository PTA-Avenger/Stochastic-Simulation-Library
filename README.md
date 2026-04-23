# Stochastic Simulation Library

A professional-grade .NET 10 library implementing 15+ stochastic simulation algorithms across 5 mathematical families.

## Features

- **Sampling Algorithms**: Monte Carlo, Latin Hypercube, Halton, Sobol.
- **Stochastic Chemical Kinetics (SSA)**: Gillespie Direct, Next Reaction (Gibson-Bruck), Tau-Leaping, Hybrid.
- **MCMC**: Metropolis-Hastings, Gibbs Sampler (with Multivariate Normal built-in).
- **Optimization**: Simulated Annealing, Genetic Algorithms (with portfolio optimization demo).
- **Stochastic Processes**: Euler-Maruyama (GBM, OU, CIR) and Random Walks.
- **Performance**: High-performance parallel engines, zero-allocation `Span<T>` sampling, and `ArrayPool` memory management.
- **Cloud-Native**: ASP.NET Core Web API with Swagger documentation and JSON/CSV export capabilities.

## Architecture

The project is structured into a clean, modular solution:

- `StochasticSim.Core`: Shared abstractions and distribution math (via MathNet.Numerics).
- `StochasticSim.Algorithms`: Low-discrepancy sampling sequences.
- `StochasticSim.Kinetics`: Discrete stochastic reaction simulators.
- `StochasticSim.Mcmc`: Markov Chain Monte Carlo samplers.
- `StochasticSim.Optimization`: Heuristic and evolutionary optimizers.
- `StochasticSim.Processes`: Continuous and discrete random process paths.
- `StochasticSim.Performance`: Parallelization wrappers and memory utilities.
- `StochasticSim.Api`: RESTful API surface.

## Big-O Complexity

| Algorithm | Family | Time Complexity |
|---|---|---|
| Monte Carlo | Sampling | O(n) |
| Latin Hypercube | Sampling | O(n log n) |
| Next Reaction Method | SSA | O(log R) / step |
| Genetic Algorithm | Optimization | O(P * G * n) |
| Euler-Maruyama | SDE | O(N) |

## Quick Start (Web API)

1. Navigate to `src/StochasticSim.Api`.
2. Run `dotnet run`.
3. Open `http://localhost:5000/swagger` to explore the interactive API.

---
*Created as a high-impact portfolio piece for Information Systems and Backend Engineering.*
