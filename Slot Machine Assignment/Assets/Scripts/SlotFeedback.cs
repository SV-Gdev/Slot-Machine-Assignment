using System.Collections;
using TMPro;
using UnityEngine;

namespace SlotGame
{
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

        private void Awake()
        {
            if (feedbackAudioSource == null)
            {
                feedbackAudioSource = GetComponent<AudioSource>();
            }
        }

        public void SetCredits(int credits, int freeSpins = 0)
        {
            if (creditsText == null) return;

            creditsText.text = freeSpins > 0
                ? $"{credits}G  (FreeSpin-   {freeSpins})"
                : $"{credits}G";
        }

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

        public float ShowWinMessage(string message)
        {
            ShowMessage(message);
            return PlayOutcomeClip(winClip);
        }

        public float ShowLoseMessage(string message)
        {
            ShowMessage(message);
            return PlayOutcomeClip(loseClip);
        }

        public float ShowInsufficientCreditsMessage(string message = "Not enough credits")
        {
            ShowMessage(message);
            return PlayOutcomeClip(insufficientCreditsClip);
        }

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

        private float PlayOutcomeClip(AudioClip clip)
        {
            if (feedbackAudioSource == null || clip == null) return 0f;

            feedbackAudioSource.PlayOneShot(clip, outcomeVolume);
            return clip.length;
        }
    }
}