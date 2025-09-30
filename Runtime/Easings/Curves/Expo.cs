using System;

// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Expo : TweenCurve
    {
        protected override CurveType Type => CurveType.EXPO;

        protected override float In(float t)
            => t == default ? default : MathF.Pow(2f, 10f * (t - 1f));
    }
}
