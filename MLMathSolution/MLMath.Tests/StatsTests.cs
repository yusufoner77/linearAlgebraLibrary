using Xunit;
using MLMath.Core;
using MLMath.Stats;

namespace MLMathSolution
{
    public class StatsTests
    {
        private const double Tolerance = 1e-12;

        [Fact]

        public void MeanTest()
        {
            double[] x = { 1, 2, 3 };
            Vector v = new Vector(x);
            var result = Descriptive.Mean(v);
            
            Assert.Equal(2, result);
        }

        [Fact]

        public void StandardDeviationTest()
        {
            double[] x = { 1, 2, 3 };
            Vector v = new Vector(x);

            var result1 = Descriptive.Variance(v, true);
            var result2 = Descriptive.Variance(v, false);
            
            Assert.Equal(1, result1);
            Assert.Equal((2.0 / 3), result2,  Tolerance);
        }
    }
}