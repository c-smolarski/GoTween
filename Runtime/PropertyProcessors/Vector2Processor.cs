using System;
using UnityEngine;

namespace GoTween.Packages.com.isartdigital.gotween.Runtime.PropertyProcessors
{
    public class Vector2Processor : PropertyProcessor<Vector2>
    {
        public override Vector2 Lerp(Vector2 start, Vector2 end, float t)
            => Vector2.LerpUnclamped(start, end, t);
    }
}
