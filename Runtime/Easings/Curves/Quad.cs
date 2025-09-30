
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Quad : TweenCurve
    {
        protected override CurveType Type => CurveType.QUAD;

        protected override float In(float t)
            => t * t;
    }
}
