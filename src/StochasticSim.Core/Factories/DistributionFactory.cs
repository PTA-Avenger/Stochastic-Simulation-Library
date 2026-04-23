using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Distributions;

namespace StochasticSim.Core.Factories;

public static class DistributionFactory
{
    public static IDistribution Uniform(double lower = 0.0, double upper = 1.0) 
        => new UniformDistribution(lower, upper);

    public static IDistribution Normal(double mean = 0.0, double stdDev = 1.0) 
        => new NormalDistribution(mean, stdDev);

    public static IDistribution Exponential(double rate = 1.0) 
        => new ExponentialDistribution(rate);

    public static IDistribution LogNormal(double mu = 0.0, double sigma = 1.0) 
        => new LogNormalDistribution(mu, sigma);

    public static IDistribution Poisson(double lambda = 1.0) 
        => new PoissonDistribution(lambda);

    public static IDistribution Gamma(double shape = 1.0, double rate = 1.0) 
        => new GammaDistribution(shape, rate);
}
