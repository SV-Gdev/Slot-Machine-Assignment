using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotGame
{
    // Handles everything the player reads and hears after an action
    public class SlotFeedback : MonoBehaviour
    {
        [SerializeField] private TMP_Text creditsText;
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private GameObject messagePanel;

        [Header("Outcome Audio")]
        [SerializeField] private AudioSource feedbackAudioSource;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip loseClip;
        [SerializeField] private AudioClip insufficientCreditsClip;
        [SerializeField, Range(0f, 1f)] private float outcomeVolume = 1f;

        // If no audio source was assigned we grab the one on this object
        private void Awake()
        {
            if (feedbackAudioSource == null)
            {
                feedbackAudioSource = GetComponent<AudioSource>();
            }
        }

        // Writes the credit balance on screen and adds the free spin count when there is one
        public void SetCredits(int credits, int freeSpins = 0)
        {
            if (creditsText == null) return;

            creditsText.text = freeSpins > 0
                ? $"{credits}G  (FreeSpin-   {freeSpins})"
                : $"{credits}G";
        }

        // Opens the message panel and puts the given text inside it
        public void ShowMessage(string message)
        {
            if (messagePanel != null)
            {
                messagePanel.SetActive(true);
            }

            if (messageText != null)
            {
                messageText.text = message;
            }
        }

        // Shows the win text and plays the happy sound and returns how long the sound lasts
        public float ShowWinMessage(string message)
        {
            ShowMessage(message);
            return PlayOutcomeClip(winClip);
        }

        // Same idea as the win version but with the losing sound
        public float ShowLoseMessage(string message)
        {
            ShowMessage(message);
            return PlayOutcomeClip(loseClip);
        }

        // Tells the player they cannot afford this bet and plays the matching voice line
        public float ShowInsufficientCreditsMessage(string message = "Not enough credits")
        {
            ShowMessage(message);
            return PlayOutcomeClip(insufficientCreditsClip);
        }

        // Waits for the length of the clip and then makes sure nothing is still playing
        public IEnumerator WaitForOutcomeAudio(float clipLength)
        {
            float timer = 0f;
            float maxWait = Mathf.Max(0f, clipLength);

            if (clipLength > 0f)
            {
                while (timer < maxWait)
                {
                    timer += Time.deltaTime;
                    yield return null;
                }
            }

            while (feedbackAudioSource != null && feedbackAudioSource.isPlaying)
            {
                yield return null;
            }
        }

        // Plays a sound once
        // If the sound or speaker is missing it returns zero so the game does not wait for nothing
        private float PlayOutcomeClip(AudioClip clip)
        {
            if (feedbackAudioSource == null || clip == null) return 0f;

            feedbackAudioSource.PlayOneShot(clip, outcomeVolume);
            return clip.length;
        }
    }
}