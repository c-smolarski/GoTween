using GoTween.PropertyProcessors;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;

// Author : Camille SMOLARSKI

namespace GoTween
{
    public class PropertyProcessor
    {
        private static ReadOnlyDictionary<Type, PropertyProcessor> defaultProcessors;
        
        static PropertyProcessor()
        {
            Type baseType = typeof(PropertyProcessor);
            Dictionary<Type, PropertyProcessor> dict = new();

            foreach (Type type in Assembly.GetAssembly(baseType).GetTypes().Where(t => t.IsSubclassOf(baseType) && !t.IsAbstract && !t.IsGenericType && t.BaseType.IsGenericType))
                dict.Add(type.BaseType.GetGenericArguments()[default], (PropertyProcessor)Activator.CreateInstance(type));
            defaultProcessors = new(dict);
        }

        internal static PropertyProcessor<T> GetProcessor<T>() where T: struct
        {
            if (defaultProcessors.ContainsKey(typeof(T)))
                return (PropertyProcessor<T>)defaultProcessors[typeof(T)];
            try
            {
                Convert.ToSingle(default(T));
                return new DefaultProcessor<T>();
            }
            catch
            {
                throw new Exception("Tweens do not support type " + nameof(T));
            }
        }
    }

    public abstract class PropertyProcessor<T>: PropertyProcessor
    {
        public abstract T Lerp(T start, T end, float t);
    }
}
