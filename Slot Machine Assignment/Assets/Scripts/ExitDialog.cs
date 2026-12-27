using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotGame
{
    public class ExitDialog : MonoBehaviour
    {
        [SerializeField] private SlotMachine machine;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button exitButton, yesButton, noButton;
        [SerializeField] private string mainMenuSceneName = "MainMenuScene";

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

        private void Open()
        {
            if ((machine == null || !machine.IsSpinning) && panel != null)
            {
                panel.SetActive(true);
            }
        }

        private void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}