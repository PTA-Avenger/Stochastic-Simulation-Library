using MathNet.Numerics.Distributions;
using StochasticSim.Core.Abstractions;

namespace StochasticSim.Core.Distributions;

public sealed class UniformDistribution : IDistribution
{
    private readonly ContinuousUniform _dist;

    public string Name => $"Uniform({_dist.Lower}, {_dist.Upper})";

    public UniformDistribution(double lower = 0.0, double upper = 1.0)
    {
        _dist = new ContinuousUniform(lower, upper);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Density(x);
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}

public sealed class NormalDistribution : IDistribution
{
    private readonly Normal _dist;

    public string Name => $"Normal(μ={_dist.Mean}, σ={_dist.StdDev})";

    public NormalDistribution(double mean = 0.0, double stdDev = 1.0)
    {
        _dist = new Normal(mean, stdDev);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Density(x);
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}

public sealed class ExponentialDistribution : IDistribution
{
    private readonly Exponential _dist;

    public string Name => $"Exponential(λ={_dist.Rate})";

    public ExponentialDistribution(double rate = 1.0)
    {
        _dist = new Exponential(rate);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Density(x);
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}

public sealed class LogNormalDistribution : IDistribution
{
    private readonly LogNormal _dist;

    public string Name => $"LogNormal(μ={_dist.Mu}, σ={_dist.Sigma})";

    public LogNormalDistribution(double mu = 0.0, double sigma = 1.0)
    {
        _dist = new LogNormal(mu, sigma);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Density(x);
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}

public sealed class PoissonDistribution : IDistribution
{
    private readonly Poisson _dist;

    public string Name => $"Poisson(λ={_dist.Lambda})";

    public PoissonDistribution(double lambda = 1.0)
    {
        _dist = new Poisson(lambda);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Probability(x); // PDF for discrete is mass function
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}

public sealed class GammaDistribution : IDistribution
{
    private readonly Gamma _dist;

    public string Name => $"Gamma(α={_dist.Shape}, β={_dist.Rate})";

    public GammaDistribution(double shape = 1.0, double rate = 1.0)
    {
        _dist = new Gamma(shape, rate);
    }

    public double InverseCdf(double p) => _dist.InverseCumulativeDistribution(p);
    public double Pdf(double x) => _dist.Density(x);
    public double Mean => _dist.Mean;
    public double Variance => _dist.Variance;
}
