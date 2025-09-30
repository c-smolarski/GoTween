using System;

// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Elastic : TweenCurve
    {
        private const float CIRCLE_THIRD = 2f * MathF.PI / 3f;

        protected override CurveType Type => CurveType.ELASTIC;

        protected override float In(float t)
            => 1f - Out(1f - t);

        protected override float Out(float time)
            => time == default
                ? default
                : time == 1f
                    ? 1f
                    : -MathF.Pow(2f, 10f * (time - 1f)) * MathF.Sin((time * 10f - 10.75f) * CIRCLE_THIRD);
    }
}
