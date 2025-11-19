using MLMath.Core;

namespace MLMath.Stats;

/// Descriptive statistics on vectors.
/// Math (1-based): μ = (1/n) Σ_i x_i;
/// Population variance: σ² = (1/n) Σ_i (x_i − μ)²;
/// Sample (unbiased) variance: s² = (1/(n−1)) Σ_i (x_i − μ)².
/// </summary>
public static class Descriptive
{
    public const double Epsilon = 1e-12;

    public static double Mean(Vector x) // find the mean of the values in a vector
    {
        if (x is null) throw new ArgumentNullException(nameof(x));
        if (x.Length() == 0) throw new ArgumentException("Vector cannot be empty.");
        
        double sum = 0;
        int n = x.Length();
        
        for (int i = 0; i < n; i++)
            sum += x[i];
        
        return sum / n;
    }

    public static double Variance(Vector x, bool unbiased = true) // find the variance of the values in vector
    // unbiased = true implies sample variance
    {
        if (x is null) throw new ArgumentNullException(nameof(x));
        if (x.Length() == 0) throw new ArgumentException("Vector cannot be empty.");
        
        int n = x.Length();
        if (unbiased && n < 2) throw new ArgumentException("Sample variance needs at least 2 values.");
        
        double mean = Mean(x);
        double sum = 0;
        
        for (int i = 0; i < n; i++)
            sum += (x[i] - mean) * (x[i] - mean);
        
        if (unbiased) 
            return sum / (n - 1);

        else return sum / n;
    }
    
    // find standard deviation using variance
    public static double StdDev(Vector x, bool unbiased = true) => Math.Sqrt(Variance(x, unbiased)); 
}