using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween
{
    public static class TweenUtils
    {
        public static Tween CreateTween(this MonoBehaviour behaviour)
        {
            return new Tween(behaviour);
        }
    }
}
