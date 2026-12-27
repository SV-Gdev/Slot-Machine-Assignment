using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SlotGame
{
    public class MainMenuManager : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button exitButton;
        [SerializeField] private string gameSceneName = "SampleScene";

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

        private void Start()
        {
            SlotTelemetryBridge.PublishState("MainMenuScene", 0, 0, false, false, "Main Menu");
        }

        public void OnPlayClicked()
        {
            SlotTelemetryBridge.PublishEvent("scene", "MainMenuScene -> SampleScene", 0, 0, 0, 0);
            SceneManager.LoadScene(gameSceneName);
        }

        public void OnExitClicked()
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}