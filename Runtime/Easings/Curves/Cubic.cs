
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Cubic : TweenCurve
    {
        protected override CurveType Type => CurveType.CUBIC;

        protected override float In(float t)
            => t * t * t;
    }
}
