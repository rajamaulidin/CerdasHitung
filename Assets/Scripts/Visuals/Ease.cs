using System;
using System.Collections;
using UnityEngine;

namespace CerdasHitung.Visuals
{
    /// <summary>
    /// Lightweight easing and coroutine tween utility running on unscaled time by default
    /// so UI transitions keep moving while paused.
    /// </summary>
    public static class Ease
    {
        public static float OutCubic(float t)
        {
            float inv = 1f - Mathf.Clamp01(t);
            return 1f - inv * inv * inv;
        }

        public static float OutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            float x = Mathf.Clamp01(t) - 1f;
            return 1f + c3 * x * x * x + c1 * x * x;
        }

        public static IEnumerator Tween(float duration, Action<float> apply, Func<float, float> ease, bool unscaled = true)
        {
            if (duration <= 0f)
            {
                apply?.Invoke(1f);
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += unscaled ? Time.unscaledDeltaTime : Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                apply?.Invoke(ease != null ? ease(t) : t);
                yield return null;
            }

            apply?.Invoke(1f);
        }

        public static IEnumerator PunchScale(Transform target, Vector3 baseScale, float peakMultiplier = 1.18f, float duration = 0.25f)
        {
            if (target == null)
            {
                yield break;
            }

            float half = duration * 0.45f;
            yield return Tween(half, k =>
            {
                if (target != null)
                {
                    target.localScale = Vector3.LerpUnclamped(baseScale, baseScale * peakMultiplier, k);
                }
            }, OutCubic, unscaled: true);

            yield return Tween(duration - half, k =>
            {
                if (target != null)
                {
                    target.localScale = Vector3.LerpUnclamped(baseScale * peakMultiplier, baseScale, k);
                }
            }, OutBack, unscaled: true);

            if (target != null)
            {
                target.localScale = baseScale;
            }
        }
    }
}
