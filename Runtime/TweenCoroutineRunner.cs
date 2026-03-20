using UnityEngine;

// Author : Camille SMOLARSKI

namespace GoTween
{
    internal class TweenCoroutineRunner : MonoBehaviour
    {
        public static TweenCoroutineRunner Instance { get; private set; }

        private void Awake()
        {
            if (Instance)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void AutoCreate()
        {
            GameObject go = new(nameof(TweenCoroutineRunner), typeof(TweenCoroutineRunner));
            DontDestroyOnLoad(go);
            go.hideFlags = HideFlags.HideAndDontSave | HideFlags.HideInInspector;
        }
    }
}