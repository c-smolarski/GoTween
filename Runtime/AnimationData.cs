using GoTween.Easings;
using System;

namespace GoTween
{
    [Serializable]
    public class AnimationData<T>
        where T : struct
    {
        public T endValue;
        public float duration;
        public CurveType curve;
        public EaseType ease;

        public AnimationData() { }

        public AnimationData(T endValue, float duration, CurveType curve = CurveType.LINEAR, EaseType ease = EaseType.IN)
        {
            this.endValue = endValue;
            this.duration = duration;
            this.curve = curve;
            this.ease = ease;
        }
    }
}
