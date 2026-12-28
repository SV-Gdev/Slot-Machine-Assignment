using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    // Manages the bet buttons along with the exit and help buttons
    public class BetMenu : MonoBehaviour
    {
        [SerializeField] private SlotMachine slotMachine;
        [SerializeField] private Button bet10Button;
        [SerializeField] private Button bet50Button;
        [SerializeField] private Button bet100Button;
        [SerializeField] private Button exitButton;
        [SerializeField] private Button paytableButton;

        [Header("Audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip buttonClickClip;
        [SerializeField, Range(0f, 1f)] private float clickVolume = 1f;

        [Header("Panels")]
        [SerializeField] private GameObject exitPanel;
        [SerializeField] private GameObject paytablePanel;

        // Gives every button its job
        private void Awake()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            BindButton(bet10Button, () => SelectBet(10));
            BindButton(bet50Button, () => SelectBet(50));
            BindButton(bet100Button, () => SelectBet(100));
            BindButton(exitButton, OpenExitPanel);
            BindButton(paytableButton, OpenPaytablePanel);
        }

        // Clears old actions from a button and makes it click and then do its task
        private void BindButton(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null) return;

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                PlayClickSound();
                action.Invoke();
            });
        }

        // Plays the small click noise
        private void PlayClickSound()
        {
            if (audioSource == null || buttonClickClip == null) return;

            audioSource.PlayOneShot(buttonClickClip, clickVolume);
        }

        // Sends the chosen amount to the slot machine unless it is already busy
        private void SelectBet(int amount)
        {
            if (slotMachine == null || slotMachine.IsSpinning) return;
            slotMachine.StartSpin(amount);
        }

        // Shows the leave game box
        private void OpenExitPanel()
        {
            if (exitPanel != null)
            {
                exitPanel.SetActive(true);
            }
        }

        // Shows the payout help window
        private void OpenPaytablePanel()
        {
            if (paytablePanel != null)
            {
                paytablePanel.SetActive(true);
            }
        }

        // Locks or unlocks all the buttons together
        public void SetInteractable(bool interactable)
        {
            if (bet10Button != null) bet10Button.interactable = interactable;
            if (bet50Button != null) bet50Button.interactable = interactable;
            if (bet100Button != null) bet100Button.interactable = interactable;
            if (exitButton != null) exitButton.interactable = interactable;
            if (paytableButton != null) paytableButton.interactable = interactable;
        }
    }
}