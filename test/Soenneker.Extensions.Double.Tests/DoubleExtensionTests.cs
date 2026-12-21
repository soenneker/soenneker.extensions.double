
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.Extensions.Double.Tests;

public class DoubleExtensionTests
{
    [Test]
    public void Default()
    {

    }

    [Test]
    public async ValueTask NearlyEqual_accepts_matching_infinities(CancellationToken cancellationToken)
    {
        await Assert.That(double.PositiveInfinity.NearlyEqual(double.PositiveInfinity, 0)).IsTrue();
        await Assert.That(double.NegativeInfinity.NearlyEqual(double.NegativeInfinity, 0)).IsTrue();
    }

    [Test]
    public async ValueTask NearlyEqual_rejects_nonmatching_infinities_even_with_infinite_tolerance(CancellationToken cancellationToken)
    {
        await Assert.That(double.PositiveInfinity.NearlyEqual(double.NegativeInfinity, double.PositiveInfinity)).IsFalse();
        await Assert.That(double.PositiveInfinity.NearlyEqual(1, double.PositiveInfinity)).IsFalse();
    }

    [Test]
    public void Extreme_differences_and_invalid_tolerances_match_exact_equality_rules()
    {
        if (!double.MaxValue.NearlyEqual(double.MinValue, double.PositiveInfinity) ||
            double.NaN.NearlyEqual(double.NaN, double.PositiveInfinity) ||
            !1d.NearlyEqual(1d, double.NaN) || 1d.NearlyEqual(2d, -1d))
            throw new System.InvalidOperationException();
    }
}
