using System;

namespace AirSurfer
{
    public sealed class CourseProgress
    {
        private const float MinimumCourseLength = 0.001f;
        private readonly float _start;
        private readonly float _length;

        public CourseProgress(float startX, float goalX)
        {
            _start = startX;
            _length = goalX - startX;
        }

        public float At(float currentX)
        {
            return Math.Abs(_length) < MinimumCourseLength
                ? 0f
                : Math.Max(0f, Math.Min(1f, (currentX - _start) / _length));
        }
    }
}
