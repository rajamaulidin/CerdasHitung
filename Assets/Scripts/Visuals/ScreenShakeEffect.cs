using System.Collections;
using UnityEngine;

namespace CerdasHitung.Visuals
{
    /// <summary>
    /// Applies bounded damped shake to a camera or root RectTransform during earthquake/volcano reactions.
    /// </summary>
    public sealed class ScreenShakeEffect : MonoBehaviour
    {
        private Coroutine _activeShake;
        private Vector3 _originLocalPos;
        private bool _hasOrigin;

        public void Trigger(float amplitude = 0.22f, float duration = 0.45f)
        {
            if (!_hasOrigin)
            {
                _originLocalPos = transform.localPosition;
                _hasOrigin = true;
            }

            if (_activeShake != null)
            {
                StopCoroutine(_activeShake);
                transform.localPosition = _originLocalPos;
            }

            _activeShake = StartCoroutine(ShakeRoutine(amplitude, duration));
        }

        private IEnumerator ShakeRoutine(float amplitude, float duration)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float decay = 1f - Mathf.Clamp01(elapsed / duration);
                float angle = elapsed * 55f;
                float ox = Mathf.Sin(angle) * amplitude * decay;
                float oy = Mathf.Cos(angle * 1.37f) * amplitude * 0.7f * decay;
                transform.localPosition = _originLocalPos + new Vector3(ox, oy, 0f);
                yield return null;
            }

            transform.localPosition = _originLocalPos;
            _activeShake = null;
        }
    }
}
