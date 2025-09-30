
// Author : Camille SMOLARSKI
// Curve translated from https://easings.net/
// Thanks to Andrey Sitnik and Ivan Solovev for their website

namespace GoTween.Easings.Curves
{
    internal class Bounce : TweenCurve
    {
        private const float MULT = 7.5625f;
        private const float DIV = 2.75f;

        protected override CurveType Type => CurveType.BOUNCE;

        protected override float In(float t)
            => 1f - Out(1f - t);

        protected override float Out(float t)
        {

            if (t < 1f / DIV)
                return MULT * t * t;
            else if (t < 2f / DIV)
                return MULT * (t -= 1.5f / DIV) * t + 0.75f;
            else if (t < 2.5f / DIV)
                return MULT * (t -= 2.25f / DIV) * t + 0.9375f;
            else
                return MULT * (t -= 2.625f / DIV) * t + 0.984375f;
        }
    }
}
