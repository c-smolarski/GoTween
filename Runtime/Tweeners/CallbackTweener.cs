using System;

// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween.Tweeners
{
    public sealed class CallbackTweener : Tweener
    {
        private readonly Action _action;

        internal CallbackTweener(Action action, float delay)
            : base(delay)
                => _action = action;

        protected override void OnUpdate(float lerpValue)
        {
            if (lerpValue >= 1f)
                _action();
        }
    }
}
