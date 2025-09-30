using GoTween.Tweeners;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Author : Camille SMOLARSKI
// Code reworked from/inspired by Godot tweens, all credit goes to Godot Foundation.
// https://github.com/godotengine/godot/blob/master/scene/animation/tween.cpp

namespace GoTween
{
    public class Tween
    {
        public event Action Finished;
        public event Action<int> StepFinished;

        public enum UpdateMode
        {
            DEFAULT,
            FIXED,
            LATE
        }

        public bool Playing { get; private set; }
        public bool DefaultParallel
        {
            get => _defaultParallel;
            set => _defaultParallel = _currentParallel = value;
        }

        public bool autoStart = true;
        public UpdateMode updateMode = default;

        private readonly MonoBehaviour _obj;
        private readonly List<List<Tweener>> _tweeners = new();
        private bool _currentParallel, _defaultParallel;
        private float _elapsedTime;
        private int _currentStep;

        public Tween(MonoBehaviour behaviour)
        {
            _obj = behaviour;
            _obj.StartCoroutine(AutoStart());
        }

        public void Start()
        {
            if (Playing)
                return;

            if (_tweeners.Count == default)
            {
                Debug.LogWarning("Tween started with no tweeners");
                return;
            }

            _obj.StartCoroutine(TweenLoop());
            Playing = true;
        }

        private IEnumerator AutoStart()
        {
            yield return new WaitForEndOfFrame();
            if (autoStart)
                Start();
        }

        private IEnumerator TweenLoop()
        {
            float stepDuration = default;
            YieldInstruction instruction = updateMode == UpdateMode.DEFAULT ? null : updateMode == UpdateMode.FIXED ? new WaitForFixedUpdate() : new WaitForEndOfFrame();
            Func<float> deltaTime = updateMode == UpdateMode.FIXED ? () => Time.fixedDeltaTime : () => Time.deltaTime;
            while (_currentStep < _tweeners.Count)
            {
                _elapsedTime = default;
                foreach (Tweener tweener in _tweeners[_currentStep])
                    stepDuration = Mathf.Max(tweener.TotalDuration, stepDuration);

                while (_elapsedTime < stepDuration)
                {
                    _elapsedTime = Mathf.Clamp(_elapsedTime + deltaTime(), default, stepDuration);
                    foreach (Tweener tweener in _tweeners[_currentStep])
                        tweener.Update(_elapsedTime);
                    yield return instruction;
                }
                StepFinished?.Invoke(_currentStep);
                _currentStep++;
            }
            Finished?.Invoke();
        }

        public Tween Parallel()
        {
            _currentParallel = true;
            return this;
        }

        public Tween Chain()
        {
            _currentParallel = false;
            return this;
        }

        private T Append<T>(T tweener)
            where T : Tweener
        {
            AddTweenerToList(_tweeners.Count + (!_currentParallel || _tweeners.Count == default ? default : -1), tweener);
            _currentParallel = _defaultParallel;
            return tweener;
        }

        private void AddTweenerToList(int idx, Tweener tweener)
        {
            if (idx < _tweeners.Count)
                _tweeners[idx].Add(tweener);
            else
                _tweeners.Add(new() { tweener });
        }

        public Tweener TweenInterval(float duration)
            => Append(new Tweener(duration));

        public CallbackTweener TweenCallback(Action action, float duration)
            => Append(new CallbackTweener(action, duration));

        public PropertyTweener TweenAction(Action<float> action, float duration)
            => Append(new PropertyTweener(action, duration));

        public PropertyTweener TweenProperty<T>(Action<T> valueSetter, T start, T end, PropertyProcessor<T> processor, float duration)
            => TweenAction(t => valueSetter(processor.Lerp(start, end, t)), duration);

        public PropertyTweener TweenProperty<T>(Action<T> valueSetter, T start, T end, float duration)
            where T : struct
            => TweenProperty(valueSetter, start, end, PropertyProcessor.GetProcessor<T>(), duration);
    }
}
