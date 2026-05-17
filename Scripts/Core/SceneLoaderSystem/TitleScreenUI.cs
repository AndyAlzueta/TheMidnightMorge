

using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace MidnightMorgue.UI
{
    public class TitleScreenUI : MonoBehaviour
    {
     

        [Header("Panels")]
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject creditsPanel;

  

        [Header("Main buttons")]
        [SerializeField] private Button enterButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button exitButton;

        private GameObject _activePanel;

   

        private void Awake()
        {
            enterButton.onClick.AddListener(OnEnterPressed);
            optionsButton.onClick.AddListener(OnOptionsPressed);
            creditsButton.onClick.AddListener(OnCreditsPressed);
            exitButton.onClick.AddListener(OnExitPressed);
        }

        private async void Start()
        {
            ShowPanel(mainPanel);
            SetMainButtonsInteractable(false);

            await Task.Yield();

            if (Core.SceneLoader.Instance != null)
                await Core.SceneLoader.Instance.TriggerInitialFadeIn();

            SetMainButtonsInteractable(true);
        }

        private void OnDestroy()
        {
            enterButton.onClick.RemoveListener(OnEnterPressed);
            optionsButton.onClick.RemoveListener(OnOptionsPressed);
            creditsButton.onClick.RemoveListener(OnCreditsPressed);
            exitButton.onClick.RemoveListener(OnExitPressed);
        }

 

        private void OnEnterPressed()
        {
            SetMainButtonsInteractable(false);
            Core.GameFlowController.Instance.GoToCharacterSelect();
        }

        private void OnOptionsPressed() => ShowPanel(optionsPanel);
        private void OnCreditsPressed() => ShowPanel(creditsPanel);

        public void OnBackPressed() => ShowPanel(mainPanel);

        private void OnExitPressed()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

     

        private void ShowPanel(GameObject target)
        {
            if (_activePanel != null)
                _activePanel.SetActive(false);

            target.SetActive(true);
            _activePanel = target;
        }

        private void SetMainButtonsInteractable(bool value)
        {
            enterButton.interactable = value;
            optionsButton.interactable = value;
            creditsButton.interactable = value;
            exitButton.interactable = value;
        }
    }
}