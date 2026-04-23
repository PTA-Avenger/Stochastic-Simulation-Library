namespace StochasticSim.Core.Results;

/// <summary>Descriptive statistics computed from a sample array.</summary>
public sealed class DescriptiveStats
{
    public double Mean { get; init; }
    public double Variance { get; init; }
    public double StdDev { get; init; }
    public double Min { get; init; }
    public double Max { get; init; }
    public double P5 { get; init; }
    public double P25 { get; init; }
    public double P50 { get; init; }
    public double P75 { get; init; }
    public double P95 { get; init; }
    public int SampleCount { get; init; }

    public static DescriptiveStats Compute(double[] samples)
    {
        if (samples is null || samples.Length == 0)
            throw new ArgumentException("Cannot compute stats on an empty array.", nameof(samples));

        int n = samples.Length;
        double sum = 0, sumSq = 0;
        foreach (var x in samples) { sum += x; sumSq += x * x; }
        double mean = sum / n;
        double variance = (sumSq / n) - (mean * mean);

        var sorted = (double[])samples.Clone();
        Array.Sort(sorted);

        return new DescriptiveStats
        {
            Mean = mean,
            Variance = variance,
            StdDev = Math.Sqrt(variance),
            Min = sorted[0],
            Max = sorted[n - 1],
            P5 = Percentile(sorted, 5),
            P25 = Percentile(sorted, 25),
            P50 = Percentile(sorted, 50),
            P75 = Percentile(sorted, 75),
            P95 = Percentile(sorted, 95),
            SampleCount = n
        };
    }

    private static double Percentile(double[] sorted, double p)
    {
        double index = (p / 100.0) * (sorted.Length - 1);
        int lo = (int)index;
        int hi = Math.Min(lo + 1, sorted.Length - 1);
        double frac = index - lo;
        return sorted[lo] + frac * (sorted[hi] - sorted[lo]);
    }
}
