
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Back : TweenCurve
    {
        private const float MAGIC_NB = 1.70158f;

        protected override CurveType Type => CurveType.BACK;

        protected override float In(float t)
            => (MAGIC_NB + 1f) * t * t * t - MAGIC_NB * t * t;
    }
}
