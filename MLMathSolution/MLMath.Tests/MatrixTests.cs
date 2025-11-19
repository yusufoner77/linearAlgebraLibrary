using Xunit;
using MLMath.Core;

namespace MLMathSolution

{
    public class MatrixTests
    {
        private const double Tolerance = 1e-12;

        [Fact]

        public void MultiplyTest()
        {
            double[] x = { 1, 2, 3, 4, 5, 6 };
            double[] y = { 7, 8, 9, 10, 11, 12 };
            double[] z = { 58, 64, 139, 154 };

            Matrix Mx = new Matrix(2, 3, x);
            Matrix My = new Matrix(3, 2, y);
            Matrix Mz = Mx * My;

            Matrix expected = new Matrix(2, 2, z);

            for (int i = 0; i < expected.Rows; i++)
            {
                for (int j = 0; j < expected.Cols; j++)
                {
                    Assert.Equal(expected[i, j], Mz[i, j]);
                }
            }
        }

        [Fact]
        public void MatVecTest()
        {
            double[] x = { 1, 2, 3, 4, 5, 6 };
            double[] y = { 7, 8, 9 };
            double[] z = { 50, 122 };
            
            Matrix Mx = new Matrix(2, 3, x);
            Vector Vy = new Vector(y);
            Vector expected = new Vector(z);
            Vector output = Mx.MatVec(Vy);

            for (int i = 0; i < expected.Length(); i++)
            {
                Assert.Equal(expected[i], output[i] );
            }
        }

        [Fact]

        public void IdentityTest()
        {
            double[] x = { 1, 2, 3, 4 };
            Matrix Mx = new Matrix(2, 2, x);
            Matrix Mi = Matrix.Identity(2);

            Matrix result1 = Mx * Mi;
            Matrix result2 = Mi * Mx;

            for (int i = 0; i < Mx.Rows; i++)
            {
                for (int j = 0; j < Mx.Cols; j++)
                {
                    Assert.Equal(Mx[i, j], result1[i, j]);
                    Assert.Equal(Mx[i, j], result2[i, j]);
                }
            }
        }

        [Fact]

        public void TransposeTest()
        {
            double[] x = { 1, 2, 3, 4, 5, 6 };
            Matrix Mx = new Matrix(2, 3, x);
            
            Matrix result = (Mx.Transpose()).Transpose();

            for (int i = 0; i < Mx.Rows; i++)
            {
                for (int j = 0; j < Mx.Cols; j++)
                {
                    Assert.Equal(Mx[i, j], result[i, j]);
                }
            }
        }

        [Fact]

        public void NegativeEdgeTest()
        {
            double[] x = { 1, 2, 3, 4, 5, 6 };
            double[] y = { 7, 8, 9, 10 };
            Matrix Mx = new Matrix(2, 3, x);
            Matrix My = new Matrix(2, 2, y);
            
            Assert.Throws<ArgumentException>(() => Mx + My);
            Assert.Throws<ArgumentException>(() => Mx.MatMul(My));
        }
    }
}
        
        