using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Processes.EulerMaruyama;

public sealed class EulerMaruyamaProcess : IStochasticProcess
{
    public string Name => "Euler-Maruyama SDE Solver";

    public ProcessPath Simulate(ProcessParameters parameters, int? seed = null)
    {
        var sw = Stopwatch.StartNew();
        var random = seed.HasValue ? new MersenneTwister(seed.Value) : new MersenneTwister();
        
        int n = parameters.Steps;
        double dt = parameters.T / n;
        double sqrtDt = Math.Sqrt(dt);
        
        double[] t = new double[n + 1];
        double[][] values = new double[n + 1][];
        
        double current = parameters.X0;
        values[0] = new[] { current };
        t[0] = 0;

        for (int i = 1; i <= n; i++)
        {
            double dw = Normal.Sample(random, 0, 1) * sqrtDt;
            
            // Apply drift and diffusion based on ProcessType
            double drift = parameters.Drift; 
            double diffusion = parameters.Diffusion;

            switch (parameters.ProcessType.ToUpper())
            {
                case "GBM": // Geometric Brownian Motion: dX = mu*X*dt + sigma*X*dW
                    current += (drift * current * dt) + (diffusion * current * dw);
                    break;
                case "OU":  // Ornstein-Uhlenbeck: dX = theta(mu - X)dt + sigma*dW
                    // Using drift as theta, diffusion as sigma, and assuming mu=0 for simplicity
                    current += (drift * (0 - current) * dt) + (diffusion * dw);
                    break;
                case "CIR": // Cox-Ingersoll-Ross: dX = a(b - X)dt + sigma*sqrt(X)*dW
                    current += (drift * (1.0 - current) * dt) + (diffusion * Math.Sqrt(Math.Max(0, current)) * dw);
                    break;
                default:    // Standard Brownian with drift: dX = mu*dt + sigma*dW
                    current += (drift * dt) + (diffusion * dw);
                    break;
            }

            t[i] = i * dt;
            values[i] = new[] { current };
        }

        sw.Stop();
        return new ProcessPath
        {
            ProcessName = $"{Name} ({parameters.ProcessType})",
            TimeSteps = t,
            Values = values,
            Seed = seed,
            Elapsed = sw.Elapsed
        };
    }
}
