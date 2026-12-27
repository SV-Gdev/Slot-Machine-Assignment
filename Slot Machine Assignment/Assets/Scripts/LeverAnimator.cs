using System.Collections;
using UnityEngine;

namespace SlotGame
{
    public class LeverAnimator : MonoBehaviour
    {
        [Header("Lever Visuals")]
        [SerializeField] private GameObject leverUp;
        [SerializeField] private GameObject leverDown;
        [SerializeField] private float downDuration = 0.25f;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip leverPullClip;
        [SerializeField, Range(0f, 1f)] private float pullVolume = 1f;
        [SerializeField, Min(0f)] private float clipStartOffset = 0f; // Skip silence at start of file (e.g. 0.08)

        private Coroutine pullRoutine;

        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            if (audioSource != null && leverPullClip != null)
            {
                audioSource.clip = leverPullClip;
                audioSource.playOnAwake = false;
                leverPullClip.LoadAudioData(); // Preload so first pull has no decode hitch
            }

            SetLeverState(isDown: false);
        }

        public void Pull()
        {
            if (pullRoutine != null)
            {
                StopCoroutine(pullRoutine);
            }

            // Flip visual and fire audio in the exact same frame
            SetLeverState(isDown: true);
            PlayPullSoundImmediate();

            pullRoutine = StartCoroutine(ResetLeverRoutine());
        }

        private IEnumerator ResetLeverRoutine()
        {
            yield return new WaitForSeconds(downDuration);
            SetLeverState(isDown: false);
            pullRoutine = null;
        }

        private void SetLeverState(bool isDown)
        {
            if (leverUp != null) leverUp.SetActive(!isDown);
            if (leverDown != null) leverDown.SetActive(isDown);
        }

        private void PlayPullSoundImmediate()
        {
            if (audioSource == null || leverPullClip == null) return;

            audioSource.Stop();
            audioSource.clip = leverPullClip;
            audioSource.volume = pullVolume;
            audioSource.time = Mathf.Clamp(clipStartOffset, 0f, Mathf.Max(0f, leverPullClip.length - 0.01f));
            audioSource.Play();
        }
    }
}