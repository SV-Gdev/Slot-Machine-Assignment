using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotGame
{
    // Handles the two buttons on the main menu
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private string gameSceneName = "SampleScene";

        // Connects each button to what it should do
        private void Awake()
        {
            if (playButton != null)
            {
                playButton.onClick.AddListener(OnPlayClicked);
            }

            if (exitButton != null)
            {
                exitButton.onClick.AddListener(OnExitClicked);
            }
        }

        // Disconnects the buttons when the menu goes away to keep things clean
        private void OnDestroy()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveListener(OnPlayClicked);
            }

            if (exitButton != null)
            {
                exitButton.onClick.RemoveListener(OnExitClicked);
            }
        }

        // Lets the web page know the player is on the main menu
        private void Start()
        {
            SlotTelemetryBridge.PublishState("MainMenuScene", 0, 0, false, false, "Main Menu");
        }

        // Reports the scene change and then loads the game
        public void OnPlayClicked()
        {
            SlotTelemetryBridge.PublishEvent("scene", "MainMenuScene -> SampleScene", 0, 0, 0, 0);
            SceneManager.LoadScene(gameSceneName);
        }

        // Closes the game and also stops play mode while testing in the editor
        public void OnExitClicked()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}