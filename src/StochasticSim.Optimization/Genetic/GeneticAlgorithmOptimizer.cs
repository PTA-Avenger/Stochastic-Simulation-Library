using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Results;
using MathNet.Numerics.Random;
using System.Diagnostics;

namespace StochasticSim.Optimization.Genetic;

public sealed class GeneticAlgorithmOptimizer : IOptimizer
{
    public string Name => "Genetic Algorithm";

    public int PopulationSize { get; set; } = 50;
    public double MutationRate { get; set; } = 0.1;
    public int TournamentSize { get; set; } = 3;

    public OptimizationResult Optimize(Func<double[], double> objective, double[] lowerBounds, double[] upperBounds, OptimizerOptions options)
    {
        var sw = Stopwatch.StartNew();
        var random = options.Seed.HasValue ? new MersenneTwister(options.Seed.Value) : new MersenneTwister();
        
        int d = lowerBounds.Length;
        // 1. Initialize population
        var population = new List<double[]>();
        for (int i = 0; i < PopulationSize; i++)
        {
            double[] chromosome = new double[d];
            for (int k = 0; k < d; k++) chromosome[k] = lowerBounds[k] + (upperBounds[k] - lowerBounds[k]) * random.NextDouble();
            population.Add(chromosome);
        }

        double[] best = (double[])population[0].Clone();
        double bestFitness = objective(best);
        var history = new List<double>();

        for (int gen = 0; gen < options.MaxIterations; gen++)
        {
            var nextPopulation = new List<double[]>();
            
            // Elitism: carry over best
            nextPopulation.Add((double[])best.Clone());

            while (nextPopulation.Count < PopulationSize)
            {
                // 2. Selection (Tournament)
                var parent1 = TournamentSelect(population, objective, random);
                var parent2 = TournamentSelect(population, objective, random);

                // 3. Crossover (Simple arithmetic for now)
                var child1 = new double[d];
                var child2 = new double[d];
                double alpha = random.NextDouble();
                for (int k = 0; k < d; k++)
                {
                    child1[k] = alpha * parent1[k] + (1 - alpha) * parent2[k];
                    child2[k] = (1 - alpha) * parent1[k] + alpha * parent2[k];
                }

                // 4. Mutation
                Mutate(child1, lowerBounds, upperBounds, random);
                Mutate(child2, lowerBounds, upperBounds, random);

                nextPopulation.Add(child1);
                if (nextPopulation.Count < PopulationSize) nextPopulation.Add(child2);
            }

            population = nextPopulation;

            // Update best
            foreach (var ind in population)
            {
                double f = objective(ind);
                if (f < bestFitness)
                {
                    bestFitness = f;
                    best = (double[])ind.Clone();
                }
            }
            history.Add(bestFitness);
        }

        sw.Stop();
        return new OptimizationResult
        {
            OptimizerName = Name,
            BestSolution = best,
            BestFitness = bestFitness,
            FitnessHistory = history.ToArray(),
            IterationsPerformed = options.MaxIterations,
            Seed = options.Seed,
            Elapsed = sw.Elapsed
        };
    }

    private double[] TournamentSelect(List<double[]> pop, Func<double[], double> fitnessFunc, MersenneTwister random)
    {
        double[] best = pop[random.Next(pop.Count)];
        double bestF = fitnessFunc(best);
        for (int i = 1; i < TournamentSize; i++)
        {
            var ind = pop[random.Next(pop.Count)];
            double f = fitnessFunc(ind);
            if (f < bestF) { best = ind; bestF = f; }
        }
        return best;
    }

    private void Mutate(double[] chromosome, double[] lb, double[] ub, MersenneTwister random)
    {
        for (int k = 0; k < chromosome.Length; k++)
        {
            if (random.NextDouble() < MutationRate)
            {
                chromosome[k] = lb[k] + (ub[k] - lb[k]) * random.NextDouble();
            }
        }
    }
}
 public sealed class PortfolioProblem : IGeneticProblem
 {
     public int Dimension { get; }
     public double[] LowerBounds { get; }
     public double[] UpperBounds { get; }
     public double[] ExpectedReturns { get; }
     public double[][] Covariance { get; }

     public PortfolioProblem(double[] returns, double[][] cov)
     {
         Dimension = returns.Length;
         ExpectedReturns = returns;
         Covariance = cov;
         LowerBounds = new double[Dimension];
         UpperBounds = Enumerable.Repeat(1.0, Dimension).ToArray();
     }

     public double CalculateFitness(double[] w)
     {
         // Simple Markowitz: Minimize Variance - Return
         // Normalize weights to sum=1
         double sum = w.Sum();
         if (sum < 1e-9) return double.MaxValue;
         double[] normW = w.Select(x => x / sum).ToArray();

         double variance = 0;
         for (int i = 0; i < Dimension; i++)
             for (int j = 0; j < Dimension; j++)
                 variance += normW[i] * normW[j] * Covariance[i][j];

         double ret = 0;
         for (int i = 0; i < Dimension; i++) ret += normW[i] * ExpectedReturns[i];

         return variance - ret; // Min-prob
     }
 }
