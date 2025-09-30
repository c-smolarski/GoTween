using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class CharProcessor : PropertyProcessor<char>
    {
        public override char Lerp(char start, char end, float t)
            => (char)Mathf.LerpUnclamped(start, end, t);
    }
}
