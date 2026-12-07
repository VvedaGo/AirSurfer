using NUnit.Framework;

namespace AirSurfer.Tests
{
    public sealed class CourseProgressTests
    {
        [TestCase(-10f, 0f)]
        [TestCase(10f, 0f)]
        [TestCase(15f, 0.25f)]
        [TestCase(30f, 1f)]
        [TestCase(80f, 1f)]
        public void ProgressIsNormalizedAndClamped(float position, float expected)
        {
            Assert.That(new CourseProgress(10f, 30f).At(position), Is.EqualTo(expected));
        }

        [Test]
        public void DegenerateCourseNeverDividesByZero()
        {
            Assert.That(new CourseProgress(10f, 10f).At(15f), Is.Zero);
        }
    }
}
