using System;
using UnityEngine;

// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween
{
    public class Tweener
    {
        public event Action Finished;

        internal bool IsFinished { get; private set; }
        internal virtual float TotalDuration => _duration;

        private readonly float _duration;
        private float _elapsedTime;
        private bool _killed;

        internal Tweener(float duration)
            => _duration = duration;

        internal void Update(float time)
        {
            if (CanUpdate(time) && !_killed)
            {
                _elapsedTime = Mathf.Clamp(GetTimeFromStart(time), default, _duration);
                OnUpdate(_duration > 0f ? _elapsedTime / _duration : 1f);

                if (_elapsedTime >= _duration)
                    OnFinished();
            }
        }

        protected virtual bool CanUpdate(float time)
            => !IsFinished;

        protected virtual float GetTimeFromStart(float time)
            => time;

        protected virtual void OnUpdate(float lerpValue)
        { }

        private void OnFinished()
        {
            IsFinished = true;
            Finished?.Invoke();
        }

        internal void Kill()
        {
            _killed = true;
            Finished = null;
        }
    }
}
