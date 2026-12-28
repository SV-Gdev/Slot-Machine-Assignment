using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    public class JackpotSignGlow : MonoBehaviour
    {
        [SerializeField] private Image overlayImage;
        [SerializeField] private float pulseSpeed = 8f;
        [SerializeField] private float minAlpha = 0.25f;
        [SerializeField] private float maxAlpha = 0.90f;

        private Coroutine routine;

        private void Awake()
        {
            StopGlow();
        }

        public void Pulse(Color tint, float duration = -1f)
        {
            StopGlow();
            if (overlayImage == null) return;
            routine = StartCoroutine(PulseRoutine(tint, duration));
        }

        public void StopGlow()
        {
            if (routine != null)
            {
                StopCoroutine(routine);
                routine = null;
            }

            if (overlayImage != null)
            {
                Color c = overlayImage.color;
                c.a = 0f;
                overlayImage.color = c;
                overlayImage.gameObject.SetActive(false);
            }
        }

        private IEnumerator PulseRoutine(Color tint, float duration)
        {
            overlayImage.gameObject.SetActive(true);
            float elapsed = 0f;
            float t = 0f;

            while (duration < 0f || elapsed < duration)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                t += dt * pulseSpeed;

                float wave = (Mathf.Sin(t) + 1f) * 0.5f;
                Color c = tint;
                c.a = Mathf.Lerp(minAlpha, maxAlpha, wave);
                overlayImage.color = c;

                yield return null;
            }

            StopGlow();
        }
    }
}