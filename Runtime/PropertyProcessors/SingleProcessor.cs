using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class SingleProcessor : PropertyProcessor<float>
    {
        public override float Lerp(float start, float end, float t)
            => Mathf.LerpUnclamped(start, end, t);
    }
}
