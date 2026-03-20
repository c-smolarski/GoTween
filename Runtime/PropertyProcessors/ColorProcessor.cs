using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class ColorProcessor : PropertyProcessor<Color>
    {
        public override Color Lerp(Color start, Color end, float t)
            => Color.LerpUnclamped(start, end, t);
    }
}