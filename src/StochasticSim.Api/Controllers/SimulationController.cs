using Microsoft.AspNetCore.Mvc;
using StochasticSim.Core.Abstractions;
using StochasticSim.Core.Factories;
using StochasticSim.Algorithms.MonteCarlo;
using StochasticSim.Algorithms.LatinHypercube;
using StochasticSim.Algorithms.QuasiMonteCarlo;

namespace StochasticSim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SimulationController : ControllerBase
{
    private readonly MonteCarloStrategy _mc;
    private readonly LatinHypercubeStrategy _lhs;
    private readonly HaltonSequenceStrategy _halton;
    private readonly SobolSequenceStrategy _sobol;

    public SimulationController(
        MonteCarloStrategy mc, 
        LatinHypercubeStrategy lhs, 
        HaltonSequenceStrategy halton, 
        SobolSequenceStrategy sobol)
    {
        _mc = mc;
        _lhs = lhs;
        _halton = halton;
        _sobol = sobol;
    }

    [HttpPost("sampling")]
    public IActionResult RunSampling([FromBody] SamplingRequest request)
    {
        ISimulationStrategy strategy = request.Strategy.ToLower() switch
        {
            "mc" or "montecarlo" => _mc,
            "lhs" or "latinhypercube" => _lhs,
            "halton" => _halton,
            "sobol" => _sobol,
            _ => throw new ArgumentException("Unknown strategy")
        };

        IDistribution distribution = request.Distribution.ToLower() switch
        {
            "normal" => DistributionFactory.Normal(request.Param1 ?? 0, request.Param2 ?? 1),
            "uniform" => DistributionFactory.Uniform(request.Param1 ?? 0, request.Param2 ?? 1),
            "exponential" => DistributionFactory.Exponential(request.Param1 ?? 1),
            "poisson" => DistributionFactory.Poisson(request.Param1 ?? 1),
            _ => throw new ArgumentException("Unknown distribution")
        };

        var result = strategy.SampleBatch(distribution, request.Iterations, request.Seed);
        
        return Ok(new { 
            Strategy = strategy.Name,
            Distribution = distribution.Name,
            Stats = StochasticSim.Core.Results.DescriptiveStats.Compute(result),
            Samples = request.IncludeSamples ? result : null
        });
    }
}

public record SamplingRequest(
    string Strategy, 
    string Distribution, 
    int Iterations, 
    double? Param1 = null, 
    double? Param2 = null, 
    int? Seed = null,
    bool IncludeSamples = false);
