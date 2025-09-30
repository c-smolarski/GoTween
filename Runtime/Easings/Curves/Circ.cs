using System;

// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Circ : TweenCurve
    {
        protected override CurveType Type => CurveType.CIRC;

        protected override float In(float t)
            => 1f - MathF.Sqrt(1f - t * t);
    }
}
