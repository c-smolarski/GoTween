
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Quart : TweenCurve
    {
        protected override CurveType Type => CurveType.QUART;

        protected override float In(float t)
            => t * t * t * t;
    }
}
