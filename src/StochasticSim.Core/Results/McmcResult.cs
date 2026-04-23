namespace StochasticSim.Core.Results;

/// <summary>Result container for MCMC samplers.</summary>
public sealed class McmcResult
{
    public required string SamplerName { get; init; }
    /// <summary>Post-burn-in chain samples. Dimensions: [iterations - burnIn][d].</summary>
    public required double[][] Chain { get; init; }
    /// <summary>Proportion of proposed moves that were accepted. Target: 20–40% for MH.</summary>
    public double AcceptanceRate { get; init; }
    /// <summary>Effective Sample Size — accounts for chain auto-correlation.</summary>
    public double EffectiveSampleSize { get; init; }
    public int BurnIn { get; init; }
    public DateTime GeneratedAt { get; init; } = DateTime.UtcNow;
    public int? Seed { get; init; }
    public TimeSpan Elapsed { get; init; }
}
