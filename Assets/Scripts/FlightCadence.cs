using System;

namespace AirSurfer
{
    public sealed class FlightCadence
    {
        private readonly float _boardDuration;
        private float _remaining;

        public FlightCadence(float boardDuration)
        {
            if (boardDuration <= 0f)
                throw new ArgumentOutOfRangeException(nameof(boardDuration));

            _boardDuration = boardDuration;
        }

        public bool IsFlying { get; private set; }

        public bool TryStart(Func<bool> spendBoard)
        {
            if (IsFlying)
                return true;

            IsFlying = spendBoard();
            _remaining = IsFlying ? _boardDuration : 0f;
            return IsFlying;
        }

        public bool Advance(float elapsed, Func<bool> spendBoard)
        {
            if (!IsFlying)
                return false;

            _remaining -= Math.Max(0f, elapsed);
            while (_remaining <= 0f)
            {
                if (!spendBoard())
                {
                    Stop();
                    return false;
                }

                _remaining += _boardDuration;
            }

            return true;
        }

        public void Stop()
        {
            IsFlying = false;
            _remaining = 0f;
        }
    }
}
