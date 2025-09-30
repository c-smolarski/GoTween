using System;

// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Sine : TweenCurve
    {
        protected override CurveType Type => CurveType.SINE;

        protected override float In(float t)
            => 1f - MathF.Cos(t * MathF.PI / 2f);

        protected override float Out(float t)
            => MathF.Sin(t * MathF.PI / 2f);

        protected override float InOut(float t)
            => -(MathF.Cos(MathF.PI * t) - 1f) / 2f;
    }
}
