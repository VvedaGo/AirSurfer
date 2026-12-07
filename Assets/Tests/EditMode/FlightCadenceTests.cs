using NUnit.Framework;

namespace AirSurfer.Tests
{
    public sealed class FlightCadenceTests
    {
        [Test]
        public void EmptyStackDoesNotStartFlight()
        {
            var cadence = new FlightCadence(0.25f);

            Assert.That(cadence.TryStart(() => false), Is.False);
            Assert.That(cadence.IsFlying, Is.False);
        }

        [Test]
        public void StartAndRepeatedStartOnlySpendOneBoard()
        {
            var cadence = new FlightCadence(0.25f);
            int spent = 0;

            Assert.That(cadence.TryStart(() => ++spent > 0), Is.True);
            Assert.That(cadence.TryStart(() => ++spent > 0), Is.True);
            Assert.That(spent, Is.EqualTo(1));
        }

        [Test]
        public void ElapsedIntervalsSpendBoardsAndRetainRemainder()
        {
            var cadence = new FlightCadence(0.25f);
            int spent = 0;
            cadence.TryStart(() => ++spent > 0);

            Assert.That(cadence.Advance(0.625f, () => ++spent > 0), Is.True);
            Assert.That(spent, Is.EqualTo(3));
            cadence.Advance(0.125f, () => ++spent > 0);
            Assert.That(spent, Is.EqualTo(4));
        }

        [Test]
        public void LastBoardRunsOutAndFlightCannotRemainActive()
        {
            var cadence = new FlightCadence(0.25f);
            cadence.TryStart(() => true);

            Assert.That(cadence.Advance(0.25f, () => false), Is.False);
            Assert.That(cadence.IsFlying, Is.False);
        }

        [Test]
        public void ReleaseStopsChargingAndNewGestureStartsFresh()
        {
            var cadence = new FlightCadence(0.25f);
            int spent = 0;
            cadence.TryStart(() => ++spent > 0);
            cadence.Advance(0.125f, () => ++spent > 0);
            cadence.Stop();

            Assert.That(cadence.Advance(1f, () => ++spent > 0), Is.False);
            Assert.That(cadence.TryStart(() => ++spent > 0), Is.True);
            cadence.Advance(0.125f, () => ++spent > 0);
            Assert.That(spent, Is.EqualTo(2));
        }
    }
}
