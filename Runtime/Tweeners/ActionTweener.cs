using System;

// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween.Tweeners
{
    public sealed class ActionTweener : DelayableTweener<ActionTweener>
    {
        private readonly Action _action;

        internal ActionTweener(Action action, float duration)
            : base(duration)
                => _action = action;

        protected override void OnUpdate(float lerpValue)
            => _action();
    }
}