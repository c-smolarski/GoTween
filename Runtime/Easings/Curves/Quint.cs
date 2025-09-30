
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Quint : TweenCurve
    {
        protected override CurveType Type => CurveType.QUINT;

        protected override float In(float t)
            => t * t * t * t * t;
    }
}
