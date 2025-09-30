using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class Vector3Processor : PropertyProcessor<Vector3>
    {
        public override Vector3 Lerp(Vector3 start, Vector3 end, float t)
            => Vector3.LerpUnclamped(start, end, t);
    }
}
