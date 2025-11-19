namespace MLMath.Core;

/// <summary>Immutable dense 1‑D vector of doubles.</summary>
public sealed class Vector
{
    // define your data storage    
    private readonly double[] _data;
    
    // return length of data
    public int Length()
    {
        return _data.Length;
    }

    public double this[int i] => _data[i];

    public Vector(double[] data)
    {
        if (data is null) throw new ArgumentNullException(nameof(data));
        
        this._data = (double[])data.Clone();
    }

    public static Vector Zeros(int n) // return a vector of size n containing all zeros
    {
        return new Vector(new double[n]);
    }

    public static Vector Ones(int n) // return a vector of size n containing all ones
    {
        double[] ones = new double[n];
        
        for (int i = 0; i < n; i++)
            ones[i] = 1;
        return new Vector(ones);
    }
    
    // Method forms
    public Vector Add(Vector b)
    {
        if (b.Length() != this.Length()) throw new ArgumentException("Vectors must have the same length.");
        
        double[] sum = new double[this.Length()];
        
        for(int i = 0; i < Length(); i++)
            sum[i] = this[i] + b[i];
        
        return new Vector(sum);
    }

    public Vector Sub(Vector b)
    {
        if (b.Length() != this.Length()) throw new ArgumentException("Vectors must have the same length.");
        
        double[] difference = new double[this.Length()];
        
        for (int i = 0; i < Length(); i++)
            difference[i] = this[i] - b[i];
        
        return new Vector(difference);
    }

    public Vector Scale(double s)
    {
        double[] scaled = new double[this.Length()];
        
        for (int i = 0; i < Length(); i++)
            scaled[i] = s * this[i];
        
        return new Vector(scaled);
    }

    public double Dot(Vector b)
    {
        if (b.Length() != this.Length()) throw new ArgumentException("Vectors must have the same length.");

        double dot = 0;
        
        for (int i = 0; i < Length(); i++)
            dot += this[i] * b[i];
        
        return dot;
    }

    public double NormL2()
    {
        double sum = 0;
        
        for (int i = 0; i < Length(); i++)
            sum += (this[i] * this[i]);
        
        return Math.Sqrt(sum);
    }

    public double NormL1()
    {
        double sum = 0;

        for (int i = 0; i < Length(); i++)
            sum += Math.Abs(this[i]);

        return sum;
    }

    public Vector Normalize(double eps = 1e-12)
    {
        if (NormL2() == 0) throw new ArgumentException("Cannot normalize a zero vector.");
        
        double[] normalized = new double[this.Length()];
        
        double L2 = NormL2();
        
        double denominator = Math.Max(L2, eps);
        
        for (int i = 0; i < Length(); i++)
            normalized[i] = this[i] / denominator;
        
        return new Vector(normalized);
    }

    public double CosineSimilarity(Vector b, double eps = 1e-12)
    {
        double L2a = NormL2();
        double L2b = b.NormL2();

        double denominator = Math.Max(L2a * L2b, eps);
        
        return (Dot(b) / denominator);
    }

    // Operator overloads
    public static Vector operator +(Vector a, Vector b) => a.Add(b);
    public static Vector operator -(Vector a, Vector b) => a.Sub(b);

    public static Vector operator -(Vector a)
    {
        double[] negative = new double[a.Length()];
        
        for (int i = 0; i < a.Length(); i++)
            negative[i] = -a[i];
        
        return new Vector(negative);
    }
    public static Vector operator *(Vector a, double s) => a.Scale(s);  
    public static Vector operator *(double s, Vector a) => a.Scale(s);
}