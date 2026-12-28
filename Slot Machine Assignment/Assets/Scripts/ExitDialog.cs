using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotGame
{
    // The confirmation box that asks if the player really wants to leave
    public class ExitDialog : MonoBehaviour
    {
        [SerializeField] private SlotMachine machine;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button exitButton, yesButton, noButton;
        [SerializeField] private string mainMenuSceneName = "MainMenuScene";

        // Connects the exit and yes and no buttons and lets no simply close the box
        private void Awake()
        {
            if (exitButton != null)
            {
                exitButton.onClick.AddListener(Open);
            }

            if (yesButton != null)
            {
                yesButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (noButton != null)
            {
                noButton.onClick.AddListener(() =>
                {
                    if (panel != null)
                    {
                        panel.SetActive(false);
                    }
                });
            }
        }

        // Only opens the box when the reels are not spinning
        private void Open()
        {
            if ((machine == null || !machine.IsSpinning) && panel != null)
            {
                panel.SetActive(true);
            }
        }

        // Restores normal game speed and goes back to the menu
        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}