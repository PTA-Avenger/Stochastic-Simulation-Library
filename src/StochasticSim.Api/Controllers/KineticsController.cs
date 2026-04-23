using Microsoft.AspNetCore.Mvc;
using StochasticSim.Core.Abstractions;
using StochasticSim.Kinetics.GillespieDirect;

namespace StochasticSim.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KineticsController : ControllerBase
{
    private readonly GillespieDirectStrategy _direct;

    public KineticsController(GillespieDirectStrategy direct)
    {
        _direct = direct;
    }

    [HttpPost("simulate")]
    public IActionResult Simulate([FromBody] KineticsRequest request)
    {
        // Simple 1-species decay system for demo: A -> Null with rate k
        var system = new SimpleDecaySystem(request.Rate);
        var result = _direct.Simulate(system, new[] { request.InitialCount }, request.TMax, request.Seed);
        
        return Ok(result);
    }
}

public record KineticsRequest(int InitialCount, double Rate, double TMax, int? Seed = null);

internal class SimpleDecaySystem : IReactionSystem
{
    private readonly double _rate;
    public SimpleDecaySystem(double rate) => _rate = rate;

    public int SpeciesCount => 1;
    public int ReactionCount => 1;
    public string[] SpeciesNames => new[] { "A" };
    public string[] ReactionNames => new[] { "Decay" };

    public double[] Propensities(int[] state) => new[] { _rate * state[0] };
    public int[][] StoichiometryMatrix => new[] { new[] { -1 } };
}
