using Xunit;
using MLMath.Core;

namespace MLMathSolution
{
    public class VectorTests
    {
        private const double Tolerance = 1e-12;

        [Fact]

        public void AdditionSubtractionTest()
        {
            double[] x = { 3.1, 4, 5, 6 };
            double[] y = { 7, -8, 9.3, 10 };

            var Vx = new Vector(x);
            var Vy = new Vector(y);

            var sum = Vx + Vy;
            var diff = Vx - Vy;

            var expectedSum = new[] { 10.1, -4, 14.3, 16 };
            var expectedDiff = new[] { -3.9, 12, -4.3, -4 };

            for (int i = 0; i < expectedSum.Length; i++)
            {
                Assert.Equal(expectedSum[i], sum[i], Tolerance);
                Assert.Equal(expectedDiff[i], diff[i], Tolerance);
            }
        }

        [Fact]

        public void ScalarMultiplicationTest()
        {
            double[] x = {1, 2, 3, 4};
            var s = 5;
            var Vx = new Vector(x);

            var result = s * Vx;
            var result2 = Vx * s;

            var expectedScalar = new[] { 5, 10, 15, 20 };

            for (int i = 0; i < expectedScalar.Length; i++)
            {
                Assert.Equal(expectedScalar[i], result[i], Tolerance);
            }
            
            for (int i = 0; i < expectedScalar.Length; i++)
            {
                Assert.Equal(expectedScalar[i], result2[i], Tolerance);
            }
        }

        [Fact]

        public void DotProductTest()
        {
            double[] x = { 1, 2, 3, 4 };
            double[] y = { 5, 6, 7, 8 };
            var Vx = new Vector(x);
            var Vy = new Vector(y);
            
            Assert.Equal(70, Vx.Dot(Vy));
            Assert.Equal(70, Vy.Dot(Vx));
        }

        [Fact]

        public void NormsNormalizeTest()
        {
            double[] x = { 3, 4 };
            var Vx = new Vector(x);

            double[] y = { 3, -4, 5 };
            var Vy = new Vector(y);

            var expectedNormalizeResult = 0.2 * Vx;
            var z = Vx.Normalize();
            
            Assert.Equal(5, Vx.NormL2());
            Assert.Equal(12,  Vy.NormL1());
            Assert.Equal(1, Vx.Normalize().NormL2(), Tolerance);
            
            for (int i = 0; i < Vx.Length(); i++)
                Assert.Equal(expectedNormalizeResult[i], z[i], Tolerance);
        }

        [Fact]

        public void NegativeEdgeTest()
        {
            double[] x = { 1, 2, 3, 4 };
            double[] y = { 0, 0, 0 };
            var Vx = new Vector(x);
            var Vy = new Vector(y);
            
            Assert.Throws<ArgumentException>(() => Vx.Add(Vy));
            Assert.Throws<ArgumentException>(() => Vy.Normalize());
        }
    }
}

