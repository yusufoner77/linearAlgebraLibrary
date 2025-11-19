namespace MLMath.Core;

/// <summary>Immutable dense 2‑D row‑major matrix of doubles.</summary>
/// Data is stored in row major order.  So you must map the single array into a matrix, 
/// with the size of rows and columns 
/// So, [1,2,3,4,5,6,7,8,9] and a 3x3 matrix would become 3 rows, [1,2,3] [4,5,6], [7,8,9]
public sealed class Matrix
{
    // define your data as a single array of numbers.  That's how you will store it.
    private readonly double[] _data;
    private readonly int _rows;
    private readonly int _columns;
    
    // For testing
    public int Rows => _rows;
    public int Cols => _columns;

    //return the data at row, col
    public double this[int r, int c] => _data[(r * _columns) + c]; 

    public Matrix(int rows, int cols, double[] data)
    {
        // make sure the parameters are valid, and data is sized correctly to be treated as a matrix
        if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows));
        if (cols <= 0) throw new ArgumentOutOfRangeException(nameof(cols));
        if (data == null) throw new ArgumentNullException(nameof(data));
        if (data.Length != rows * cols) throw new ArgumentException("Data length does not equal rows * columns");
        
        _rows = rows;
        _columns = cols;
        _data = (double[])data.Clone();
    }

    public static Matrix Zeros(int r, int c) // return a matrix of all zeros
    {
        return new Matrix(r,c,new double[r*c]);
    }

    public static Matrix Ones(int r, int c) // return a matrix of all ones
    {
        double[] ones = new double[r*c];
        
        for (int i = 0; i < r; i++)
            ones[i] = 1;
        
        return new Matrix(r, c, ones);
    }


    public static Matrix Identity(int n) // return the identity matrix  
    {
        double[] identity = new double[n * n];
        
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (j == i)
                {
                    identity[(i * n) + j] = 1;
                }
            }
        }
        
        return new Matrix(n, n, identity);
    }
    
    // Method forms
    public Matrix Add(Matrix b) // add one matrix to another
    {
        if (this._columns != b._columns || this._rows != b._rows) throw new ArgumentException("Matrix shapes do not match");

        double[] add = new double[this._rows * this._columns];

        for (int i = 0; i < _data.Length; i++)
            add[i] = _data[i] + b._data[i];
        
        return new Matrix(this._rows, this._columns, add);
    }
    public Matrix Sub(Matrix b)  // subtract one matrix from another
    {
        if (this._columns != b._columns || this._rows != b._rows) throw new ArgumentException("Matrix shapes do not match");

        double[] sub = new double[this._rows * this._columns];

        for (int i = 0; i < _data.Length; i++)
            sub[i] = _data[i] - b._data[i];
        
        return new Matrix(this._rows, this._columns, sub);
    }

    public Matrix Transpose()  // swap rows and columns
    {
        double[] trans = new double[this._rows * this._columns];
        
        for (int i = 0; i < this._columns; i++)
        {
            for (int j = 0; j < this._rows; j++)
            {
                trans[i*_rows + j] = this[j,i];
            }
        }
        
        return new Matrix(this._columns, this._rows, trans);
    }

    public Vector MatVec(Vector x) // Matrix vector multiplication
    {
        if (this._columns != x.Length()) throw new ArgumentException("Matrix shape and vector length do not match");

        double[] result = new double[this._rows];

        for (int i = 0; i < this._rows; i++)
        {
            double sum = 0;
            
            for (int j = 0; j < this._columns; j++)
            {
                sum += this[i, j] *  x[j];
            }
            
            result[i] = sum;
        }
        
        return new Vector(result);
    }

    public Matrix MatMul(Matrix b) // Matrix matrix multiplication
    {
        if (this._columns != b._rows) throw new ArgumentException("Inner dimensions do not match");
        
        double[] result = new double[this._rows * b._columns];

        for (int i = 0; i < this._rows; i++)
        {
            for (int k = 0; k < b._columns; k++)
            {
                double sum = 0;
                
                for (int j = 0; j < this._columns; j++)
                {
                    sum += this[i, j] * b[j, k];
                }
            
                result[i * b._columns + k] = sum;
            }
        }
        return new Matrix(this._rows, b._columns, result);
    }
    
    
    // Operator overloads
    public static Matrix operator +(Matrix a, Matrix b) => a.Add(b); // add one matrix to another
    public static Matrix operator -(Matrix a, Matrix b) => a.Sub(b); // subtract one matrix from another

    public static Matrix operator -(Matrix a) // mult all matrix elements by -1
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        
        double[] neg = new double[a._rows * a._columns];

        for (int i = 0; i < neg.Length; i++)
            neg[i] = a._data[i] * (-1);

        return new Matrix(a._rows, a._columns, neg);
    }

    public static Matrix operator *(Matrix a, double s) // Scalar multiplication
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        
        double[] scalar = new double[a._rows * a._columns];

        for (int i = 0; i < scalar.Length; i++)
            scalar[i] = a._data[i] * s;
        
        return new Matrix(a._rows, a._columns, scalar);
    }

    public static Matrix operator *(double s, Matrix a) => a * s; // also Scalar multiplication

    public static Vector operator *(Matrix a, Vector x) => a.MatVec(x); // Matrix vector multiplication
    public static Matrix operator *(Matrix a, Matrix b) =>  a.MatMul(b); // Matrix matrix multiplication
}