using UnityEngine;
using UnityEngine.UI;

namespace SlotGame
{
    // Runs the help window that shows what each combination pays
    public class Paytable : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private GameObject[] pages;
        [SerializeField] private Button openButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button previousButton;
        [SerializeField] private Button nextButton;

        private int currentPage;

        // Connects the buttons and keeps the window hidden at the start
        private void Awake()
        {
            if (openButton != null)
            {
                openButton.onClick.AddListener(Open);
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(Close);
            }

            if (previousButton != null)
            {
                previousButton.onClick.AddListener(() => ShowPage(currentPage - 1));
            }

            if (nextButton != null)
            {
                nextButton.onClick.AddListener(() => ShowPage(currentPage + 1));
            }

            if (panel != null)
            {
                panel.SetActive(false);
            }

            ShowPage(0);
        }

        // Shows the window and always begins at the first page
        public void Open()
        {
            if (panel == null)
            {
                return;
            }

            panel.SetActive(true);
            ShowPage(0);
        }

        // Hides the window
        public void Close()
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        // Shows only the requested page and greys out the arrows when there is nowhere left to go
        private void ShowPage(int index)
        {
            if (pages == null || pages.Length == 0)
            {
                if (previousButton != null) previousButton.interactable = false;
                if (nextButton != null) nextButton.interactable = false;
                return;
            }

            currentPage = Mathf.Clamp(index, 0, pages.Length - 1);

            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] != null)
                {
                    pages[i].SetActive(i == currentPage);
                }
            }

            if (previousButton != null)
            {
                previousButton.interactable = currentPage > 0;
            }

            if (nextButton != null)
            {
                nextButton.interactable = currentPage < pages.Length - 1;
            }
        }
    }
}