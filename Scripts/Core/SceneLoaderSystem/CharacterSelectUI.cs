// ============================================================
//  CharacterSelectUI.cs
//
//  Jerarquía esperada:
//
//  CharacterSelectCanvas
//  └── CharacterSelectUI  ← este script
//      ├── MaleOption     ← Button
//      ├── FemaleOption   ← Button
//      ├── ConfirmButton  ← Button
//      └── BackButton     ← Button
// ============================================================

using UnityEngine;
using UnityEngine.UI;
using MidnightMorgue.Core;

namespace MidnightMorgue.UI
{
    public class CharacterSelectUI : MonoBehaviour
    {
        [Header("Option buttons")]
        [SerializeField] private Button maleButton;
        [SerializeField] private Button femaleButton;

        [Header("Action buttons")]
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button backButton;

        [Header("Selection feedback")]
        [SerializeField] private Color selectedColor = Color.white;
        [SerializeField] private Color unselectedColor = new Color(0.5f, 0.5f, 0.5f, 1f);

        // Cacheados en Awake — no GetComponent en caliente
        private Image _maleImage;
        private Image _femaleImage;

        private CharacterGender _selected = CharacterGender.Male;

        // ── Unity lifecycle ────────────────────────────────────────

        private void Awake()
        {
            _maleImage = maleButton.GetComponent<Image>();
            _femaleImage = femaleButton.GetComponent<Image>();

            maleButton.onClick.AddListener(OnMalePressed);
            femaleButton.onClick.AddListener(OnFemalePressed);
            confirmButton.onClick.AddListener(OnConfirmPressed);

        }

        private void Start() => RefreshSelectionVisuals();

        private void OnDestroy()
        {
            maleButton.onClick.RemoveListener(OnMalePressed);
            femaleButton.onClick.RemoveListener(OnFemalePressed);
            confirmButton.onClick.RemoveListener(OnConfirmPressed);
          
        }

        // ── Button handlers ────────────────────────────────────────

        private void OnMalePressed()
        {
            _selected = CharacterGender.Male;
            RefreshSelectionVisuals();
        }

        private void OnFemalePressed()
        {
            _selected = CharacterGender.Female;
            RefreshSelectionVisuals();
        }

        private void OnConfirmPressed()
        {
            SetAllButtonsInteractable(false);
            GameFlowController.Instance.ConfirmCharacterAndStartGame(_selected);
        }

        

        // ── Helpers ────────────────────────────────────────────────

        private void RefreshSelectionVisuals()
        {
            _maleImage.color = _selected == CharacterGender.Male ? selectedColor : unselectedColor;
            _femaleImage.color = _selected == CharacterGender.Female ? selectedColor : unselectedColor;
        }

        private void SetAllButtonsInteractable(bool value)
        {
            maleButton.interactable = value;
            femaleButton.interactable = value;
            confirmButton.interactable = value;
            backButton.interactable = value;
        }
    }
}