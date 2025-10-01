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

        public bool IsPlaying { get; private set; }

        /// <summary>
        /// If true, all subsequent Tweeners will be initialized as parallel to the previous one.
        /// If you want to chain tweeners while DefaultParallel is true, see tween.Chain()
        /// </summary>
        public bool DefaultParallel
        {
            get => _defaultParallel;
            set => _defaultParallel = _currentParallel = value;
        }

        /// <summary>
        /// Defaults to true.
        /// </summary>
        public bool autoStart = true;

        /// <summary>
        /// Changes when the tween is updated.
        /// The first loop call will always be at the end of the Tween's creation frame.
        /// </summary>
        public UpdateMode updateMode = default;

        private readonly MonoBehaviour _obj;
        private readonly List<List<Tweener>> _tweeners = new();
        private IEnumerator _tweenRoutine;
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
            if (IsPlaying || _tweenRoutine != null)
                return;

            if (_tweeners.Count == default)
            {
                Debug.LogWarning("Tween started with no tweeners");
                return;
            }

            _obj.StartCoroutine(_tweenRoutine = TweenLoop());
            IsPlaying = true;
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

        public void Stop()
        {
            if (!IsPlaying || _tweenRoutine == null)
                return;
            _obj?.StopCoroutine(_tweenRoutine);
            _tweenRoutine = null;
        }

        /// <summary>
        /// Next Tweener will be initialized as Parallel to the previous one.
        /// Parallel Tweeners update during the same frame.
        /// </summary>
        public Tween Parallel()
        {
            _currentParallel = true;
            return this;
        }

        /// <summary>
        /// Next Tweener will be initialized as chained after the previous one.
        /// Chained tweeners are exectuted after last chained Tweener (or longest of the last parallel Tweeners) is finished.
        /// </summary>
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

        /// <summary>
        /// Creates an interval in a Tween.
        /// A Tween with only an Interval can be considered as an (expansive) timer.
        /// Especially useful before a batch of parallel Tweeners instead of delays so that all delays are the same.
        /// </summary>
        /// <param name="duration"></param>
        public Tweener TweenInterval(float duration)
            => Append(new Tweener(duration));


        /// <summary>
        /// Calls the callback once at the end of the specified delay.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="duration"></param>
        public CallbackTweener TweenCallback(Action callback, float delay)
            => Append(new CallbackTweener(callback, delay));
        
        /// <summary>
        /// Calls the action each time the Tweener updates for the length of duration.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="duration"></param>
        public ActionTweener TweenAction(Action action, float duration)
            => Append(new ActionTweener(action, duration));

        /// <summary>
        /// Calls the action each time the Tweener updates for the length of duration.
        /// Returned float is the position of the tween affected by the chosen easing curve.
        /// With a linear curve, it will range from 0 when tween starts to 1 when tween ends.
        /// </summary>
        /// <param name="action"></param>
        /// <param name="duration"></param>
        public PropertyTweener TweenAction(Action<float> action, float duration)
            => Append(new PropertyTweener(action, duration));

        /// <summary>
        /// Lerps the provided value from start to end in duration seconds using provided processor.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="valueSetter"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="processor"></param>
        /// <param name="duration"></param>
        public PropertyTweener TweenProperty<T>(Action<T> valueSetter, T start, T end, PropertyProcessor<T> processor, float duration)
            => TweenAction(t => valueSetter(processor.Lerp(start, end, t)), duration);

        /// <summary>
        /// Lerps the provided value from start to end in duration seconds.
        /// Uses default implemented processor, if you want to tween a value which type is not supported by default, you can create your own.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="valueSetter"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="duration"></param>
        public PropertyTweener TweenProperty<T>(Action<T> valueSetter, T start, T end, float duration)
            where T : struct
            => TweenProperty(valueSetter, start, end, PropertyProcessor.GetProcessor<T>(), duration);
    }
}
