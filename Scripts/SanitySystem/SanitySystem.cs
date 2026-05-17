using System;
using System.Collections;
using UnityEngine;

namespace MidnightMorgue.Core
{
    public class SanitySystem : MonoBehaviour
    {
        // ── Enum interno ──────────────────────────────────────────────
        public enum SanityState
        {
            Stable,    // 70-100
            Unstable,  // 40-70
            Delirium,  // 10-40
            Psychosis  // 0-10
        }

        // ── Inspector: valores base ───────────────────────────────────
        [Header("Valores base")]
        [SerializeField, Range(0f, 100f)] private float _maxSanity = 100f;
        [SerializeField, Range(0f, 100f)] private float _startingSanity = 100f;
        [SerializeField, Range(0f, 5f)] private float _baseDrainRate = 1f;

        [Header("Thresholds de estado")]
        [Tooltip("Por encima → Stable")]
        [SerializeField, Range(0f, 100f)] private float _thresholdStable = 70f;
        [Tooltip("Por encima → Unstable")]
        [SerializeField, Range(0f, 100f)] private float _thresholdUnstable = 40f;
        [Tooltip("Por encima → Delirium")]
        [SerializeField, Range(0f, 100f)] private float _thresholdDelirium = 10f;

        [Header("Multiplicadores de drain por stage")]
        [SerializeField, Range(1f, 10f)] private float _tensionMultiplier = 1.5f;
        [SerializeField, Range(1f, 10f)] private float _blackoutMultiplier = 2.5f;
        [SerializeField, Range(1f, 10f)] private float _pursuitMultiplier = 4f;

        [Header("Alucinaciones")]
        [Tooltip("Qué tan rápido baja la intensidad al limpiar alucinaciones. " +
                 "0 = instantáneo · 10 = muy gradual")]
        [SerializeField, Range(0f, 10f)] private float _hallucinationFadeSpeed = 3f;

        // ── Estado público ────────────────────────────────────────────
        public static SanitySystem Instance { get; private set; }

        public float CurrentSanity { get; private set; }
        public float NormalizedSanity => CurrentSanity / _maxSanity;
        public SanityState CurrentState { get; private set; }
        public bool IsHallucinating { get; private set; }

        // ── Eventos Observer ──────────────────────────────────────────
        /// Valor actual 0-100
        public event Action<float> OnSanityChanged;
        /// (estadoAnterior, estadoNuevo)
        public event Action<SanityState, SanityState> OnStateChanged;
        /// Alucinación inicia
        public event Action OnHallucinationStart;
        /// Alucinación termina — pasa la velocidad de fade para que
        /// cada efecto decida cómo interpolarla
        public event Action<float> OnHallucinationFading;
        /// Cordura llegó a 0
        public event Action OnSanityDepleted;

        // ── Privados ──────────────────────────────────────────────────
        private float _currentDrainRate;
        private bool _drainActive;
        private bool _depleted;

        // ─────────────────────────────────────────────────────────────
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            CurrentSanity = _startingSanity;
            _currentDrainRate = _baseDrainRate;
            _drainActive = false;
            _depleted = false;

            EvaluateState(force: true);

            if (GameStageManager.Instance != null)
            {
                GameStageManager.Instance.OnStageChanged += HandleStageChanged;
                Debug.Log("SanitySystem suscrito a GameStageManager");
            }
            else
            {
                Debug.LogWarning("SanitySystem: GameStageManager.Instance es null en Start");
            }
            if (GameStageManager.Instance != null)
                HandleStageChanged(GameStage.Normal, GameStageManager.Instance.CurrentStage);
        }

        private void OnDestroy()
        {
            if (GameStageManager.Instance != null)
                GameStageManager.Instance.OnStageChanged -= HandleStageChanged;
        }

        private void Update()
        {
            if (!_drainActive || _depleted) return;
            ModifySanity(-_currentDrainRate * Time.deltaTime);
        }

        // ── API pública ───────────────────────────────────────────────

        /// Recupera cordura inmediata y limpia alucinaciones (Haloperidol)
        public void UseHaloperidol(float amount)
        {
            ModifySanity(amount);
            BeginFadeHallucination();
            _currentDrainRate = ComputeDrainRate();
        }

        /// Reduce el drain temporalmente sin recuperar cordura (Diazepam)
        public void UseDiazepam(float duration)
        {
            StartCoroutine(DiazepamCoroutine(duration));
        }

        /// Llamado por Poltergeist (StagedTrigger) vía UnityEvent<int>
        /// intensity 0-10 mapeado a daño real configurable internamente
       

        public void SetDrainActive(bool active) => _drainActive = active;

        // ── Interno ───────────────────────────────────────────────────
        private void ModifySanity(float delta)
        {
            if (_depleted) return;

            float previous = CurrentSanity;
            CurrentSanity = Mathf.Clamp(CurrentSanity + delta, 0f, _maxSanity);

            if (!Mathf.Approximately(previous, CurrentSanity))
                OnSanityChanged?.Invoke(CurrentSanity);

            EvaluateState();

            if (CurrentSanity <= 0f && !_depleted)
            {
                _depleted = true;
                _drainActive = false;
                OnSanityDepleted?.Invoke();
            }
        }
        public void ApplyDamage(float amount)
        {
            ModifySanity(-amount);
        }

        private void EvaluateState(bool force = false)
        {
            SanityState newState =
                CurrentSanity > _thresholdStable ? SanityState.Stable :
                CurrentSanity > _thresholdUnstable ? SanityState.Unstable :
                CurrentSanity > _thresholdDelirium ? SanityState.Delirium :
                                                     SanityState.Psychosis;

            if (!force && newState == CurrentState) return;

            SanityState previous = CurrentState;
            CurrentState = newState;
            OnStateChanged?.Invoke(previous, newState);

            bool shouldHallucinate = newState >= SanityState.Delirium;

            if (shouldHallucinate && !IsHallucinating)
            {
                IsHallucinating = true;
                OnHallucinationStart?.Invoke();
            }
            else if (!shouldHallucinate && IsHallucinating)
            {
                BeginFadeHallucination();
            }
        }

        private void BeginFadeHallucination()
        {
            if (!IsHallucinating) return;
            IsHallucinating = false;
            // Cada suscriptor recibe la velocidad y decide cómo interpolarla
            OnHallucinationFading?.Invoke(_hallucinationFadeSpeed);
        }
        private void HandleStageChanged(GameStage previous, GameStage newStage)
        {
            Debug.Log($"SanitySystem: stage cambió a {newStage}, drainActive={newStage != GameStage.Normal && newStage != GameStage.Endgame}");
            _drainActive = newStage != GameStage.Normal && newStage != GameStage.Endgame;
            _currentDrainRate = ComputeDrainRate();
        }
        private float ComputeDrainRate()
        {
            if (GameStageManager.Instance == null) return _baseDrainRate;
            return GameStageManager.Instance.CurrentStage switch
            {
                GameStage.Tension => _baseDrainRate * _tensionMultiplier,
                GameStage.Blackout => _baseDrainRate * _blackoutMultiplier,
                GameStage.Pursuit => _baseDrainRate * _pursuitMultiplier,
                _ => _baseDrainRate
            };
        }
      
        private IEnumerator DiazepamCoroutine(float duration)
        {
            float rateAntes = _currentDrainRate;
            _currentDrainRate *= 0.5f;
            yield return new WaitForSeconds(duration);
            // Solo restaura si no cambió de stage mientras tanto
            if (Mathf.Approximately(_currentDrainRate, rateAntes * 0.5f))
                _currentDrainRate = rateAntes;
        }

 
    }
}