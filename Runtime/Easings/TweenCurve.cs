using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

// Author : Camille SMOLARSKI

namespace GoTween.Easings
{
    internal abstract class TweenCurve
    {
        public static readonly Func<float, float> Linear = t => t;

        private static ReadOnlyDictionary<CurveType, TweenCurve> curves;

        protected abstract CurveType Type { get; }

        static TweenCurve()
        {
            Type baseType = typeof(TweenCurve);
            TweenCurve curve;
            Dictionary<CurveType, TweenCurve> dict = new();

            foreach (Type type in Assembly.GetAssembly(baseType).GetTypes().Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract))
            {
                curve = (TweenCurve)Activator.CreateInstance(type);
                dict.Add(curve.Type, curve);
            }
            curves = new(dict);
        }

        protected abstract float In(float t);

        protected virtual float Out(float t)
            => 1f - In(1f - t);

        protected virtual float InOut(float t)
            => ComposedCurve(In, t);


        private float OutIn(float t)
            => ComposedCurve(Out, t);

        private float ComposedCurve(Func<float, float> func, float t)
            => t < 0.5f ? func(t * 2f) / 2f : 1f - func((1f - t) * 2f) / 2f;

        public static Func<float, float> GetCurve(CurveType curveType, EaseType easeType)
        {
            if (!curves.ContainsKey(curveType))
                return Linear;

            switch (easeType)
            {
                default:
                case EaseType.IN:
                    return curves[curveType].In;
                case EaseType.OUT:
                    return curves[curveType].Out;
                case EaseType.IN_OUT:
                    return curves[curveType].InOut;
                case EaseType.OUT_IN:
                    return curves[curveType].OutIn;
            }
        }
    }
}