// ============================================================
//  GameFlowController.cs
//  Singleton — lives in the Boot scene (DontDestroyOnLoad).
//
//  Knows the NARRATIVE order of scenes and which ending to load.
//  Delegates all actual loading to SceneLoader.
//
//  This separation means:
//    • SceneLoader never needs to change when the story changes.
//    • GameFlowController never needs to know HOW scenes load.
//    • Each class has exactly one reason to change (SRP).
//
//  Usage examples:
//    GameFlowController.Instance.GoToTitleScreen();
//    GameFlowController.Instance.GoToCharacterSelect();
//    GameFlowController.Instance.StartGame();
//    GameFlowController.Instance.TriggerEnding(EndingType.Escape);
// ============================================================

using UnityEngine;

namespace MidnightMorgue.Core
{
    // Represents the two possible endings (extensible if more are added later).
    public enum EndingType
    {
        Escape,   // Desenlace 1: psychiatric ward
        Capture   // Desenlace 2: cremation / committed
    }

    public class GameFlowController : MonoBehaviour
    {
        // ── Singleton ──────────────────────────────────────────────

        public static GameFlowController Instance { get; private set; }

        // ── Character selection state ──────────────────────────────

        // Stored here so any system can query which character was chosen.
        public CharacterGender SelectedGender { get; private set; } = CharacterGender.Male;

        // ── Unity lifecycle ────────────────────────────────────────

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // ── Public navigation API ──────────────────────────────────

        /// Called by a "New Game" or "Start" button on the title screen.
        public void GoToTitleScreen()
        {
            SceneLoader.Instance.LoadScene(SceneID.TitleScreen);
        }

        /// Called from TitleScreen when the player presses "Play".
        public void GoToCharacterSelect()
        {
           

            if (SceneLoader.Instance == null)
            {
                Debug.LogError("¡ERROR! SceneLoader.Instance es NULO. No hay un objeto SceneLoader en la escena.");
                return;
            }

            SceneLoader.Instance.LoadScene(SceneID.CharacterSelect);
            Debug.Log("Llamada a SceneLoader realizada con éxito");
        }

        /// Called from CharacterSelectUI after the player confirms their character.
        public void ConfirmCharacterAndStartGame(CharacterGender gender)
        {
            SelectedGender = gender;
            SceneLoader.Instance.LoadScene(SceneID.MorgueLevel);
        }

        /// Called from gameplay systems when the narrative concludes.
        /// E.g.: SanitySystem calls this when sanity hits 0 → Capture.
        ///        EscapeSystem calls this on successful escape → Escape.
        public void TriggerEnding(EndingType ending)
        {
            string targetScene = ending switch
            {
                EndingType.Escape => SceneID.EndEscape,
                EndingType.Capture => SceneID.EndCapture,
                _ => SceneID.EndEscape
            };

            SceneLoader.Instance.LoadScene(targetScene);
        }

        /// Quit to title (e.g. from a pause menu).
        public void QuitToTitle()
        {
            SceneLoader.Instance.LoadScene(SceneID.TitleScreen);
        }
    }

    // ── Supporting types ───────────────────────────────────────────

    public enum CharacterGender
    {
        Male,
        Female
    }
}