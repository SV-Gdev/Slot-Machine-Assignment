using System.Collections;
using UnityEngine;

namespace SlotGame
{
    // Makes the lever look and sound like it is being pulled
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
        [SerializeField, Min(0f)] private float clipStartOffset = 0f;

        private Coroutine pullRoutine;

        // Loads the pull sound early so the first pull has no delay and rests the lever up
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
                leverPullClip.LoadAudioData();
            }

            SetLeverState(isDown: false);
        }

        // Drops the lever and plays the sound at the same moment then schedules the return
        public void Pull()
        {
            if (pullRoutine != null)
            {
                StopCoroutine(pullRoutine);
            }

            SetLeverState(isDown: true);
            PlayPullSoundImmediate();

            pullRoutine = StartCoroutine(ResetLeverRoutine());
        }

        // Waits a short moment and lifts the lever back up
        private IEnumerator ResetLeverRoutine()
        {
            yield return new WaitForSeconds(downDuration);
            SetLeverState(isDown: false);
            pullRoutine = null;
        }

        // Swaps between the raised picture and the lowered picture
        private void SetLeverState(bool isDown)
        {
            if (leverUp != null) leverUp.SetActive(!isDown);
            if (leverDown != null) leverDown.SetActive(isDown);
        }

        // Restarts the sound from the chosen point so any silence at the beginning is skipped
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