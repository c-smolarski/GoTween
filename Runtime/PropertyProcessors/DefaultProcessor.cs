using System;
using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween.PropertyProcessors
{
    internal class DefaultProcessor<T> : PropertyProcessor<T>
    {
        public override T Lerp(T start, T end, float t)
            => (T)Convert.ChangeType(Mathf.LerpUnclamped(Convert.ToSingle(start), Convert.ToSingle(end), t), typeof(T));
    }
}
