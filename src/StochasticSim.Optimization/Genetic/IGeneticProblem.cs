namespace StochasticSim.Optimization.Genetic;

public interface IGeneticProblem
{
    int Dimension { get; }
    double[] LowerBounds { get; }
    double[] UpperBounds { get; }
    double CalculateFitness(double[] chromosome);
}
