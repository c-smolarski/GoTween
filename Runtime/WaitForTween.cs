using UnityEngine;

namespace GoTween
{
    /// <summary>
    /// Yields until tween stops.
    /// </summary>
    public sealed class WaitForTween : CustomYieldInstruction
    {
        public override bool keepWaiting => !_finished;

        private readonly Tween _tween;
        private bool _finished;

        public WaitForTween(Tween tween)
        {
            if (tween.IsDead)
            {
                _finished = true;
                return;
            }

            _tween = tween;
            _tween.Stopped += OnTweenStop;
        }

        private void OnTweenStop()
        {
            _tween.Stopped -= OnTweenStop;
            _finished = true;
        }
    }
}
