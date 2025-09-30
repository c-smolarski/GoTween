using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class QuaternionProcessor : PropertyProcessor<Quaternion>
    {
        public override Quaternion Lerp(Quaternion start, Quaternion end, float t)
            => Quaternion.Lerp(start, end, t);
    }
}
