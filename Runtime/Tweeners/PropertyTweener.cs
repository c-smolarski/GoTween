using GoTween.Easings;
using System;
using UnityEngine;

// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween.Tweeners
{
    public sealed class PropertyTweener : DelayableTweener<PropertyTweener>
    {
        private readonly Action<float> _onUpdate;
        private Func<float, float> _curve = TweenCurve.Linear;

        internal PropertyTweener(Action<float> action, float duration)
            : base(duration) => _onUpdate = action;

        protected override void OnUpdate(float lerpValue)
            => _onUpdate(_curve(lerpValue));

        public PropertyTweener SetEasing(CurveType curveType, EaseType easeType = EaseType.IN)
        {
            _curve = TweenCurve.GetCurve(curveType, easeType);
            return this;
        }

        public PropertyTweener SetEasing(AnimationCurve curve)
        {
            _curve = t => curve.Evaluate(t);
            return this;
        }
    }
}
