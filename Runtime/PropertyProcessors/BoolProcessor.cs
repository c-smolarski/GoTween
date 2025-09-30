
// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class BoolProcessor : PropertyProcessor<bool>
    {
        public override bool Lerp(bool start, bool end, float t)
            => t < 1f ? start : end;
    }
}
