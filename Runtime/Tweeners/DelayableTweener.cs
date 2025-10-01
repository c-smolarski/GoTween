
// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween.Tweeners
{
    public abstract class DelayableTweener<T> : Tweener
        where T : DelayableTweener<T>
    {
        internal override float TotalDuration => _delay + base.TotalDuration;

        protected float _delay;

        internal DelayableTweener(float duration)
            : base(duration) { }

        protected override bool CanUpdate(float timeSinceStepStart)
            => base.CanUpdate(timeSinceStepStart) && timeSinceStepStart >= _delay;

        protected override float GetTimeFromStart(float timeSinceStepStart)
            => timeSinceStepStart - _delay;

        /// <summary>
        /// Tweener will start after duration seconds.
        /// </summary>
        /// <param name="delay"></param>
        public T SetDelay(float delay)
        {
            _delay = delay;
            return (T)this;
        }
    }
}
