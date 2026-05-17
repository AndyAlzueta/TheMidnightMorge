using System;
using UnityEngine;

namespace MidnightMorgue.Core
{
    public class GameStageManager : MonoBehaviour
    {
        public static GameStageManager Instance { get; private set; }

        public GameStage CurrentStage { get; private set; } = GameStage.Normal;

        public event Action<GameStage, GameStage> OnStageChanged; // (anterior, nuevo)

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

        public void AdvanceToStage(GameStage newStage)
        {
            if (newStage == CurrentStage) return;

            GameStage previous = CurrentStage;
            CurrentStage = newStage;
   

            OnStageChanged?.Invoke(previous, newStage);
            Debug.Log($"Entrado a {newStage}");
        }

        public bool IsAtLeast(GameStage stage) => CurrentStage >= stage;

        public void ResetToNormal()
        {
            AdvanceToStage(GameStage.Normal);
        }
    }
}
namespace MidnightMorgue.Core
{
    public enum GameStage
    {
        Normal,
        Tension,
        Blackout,
        Pursuit,
        Endgame
    }
}