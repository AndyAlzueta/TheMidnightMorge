// ============================================================
//  SceneLoader.cs
//  Singleton — lives in the TitleScreen scene (DontDestroyOnLoad).
//
//  Responsibilities (SRP):
//    • Load scenes asynchronously with allowSceneActivation control.
//    • Coordinate transition effects (referencia por SerializeField).
//    • Expose a clean public API to the rest of the project.
//    • Expose loading progress (0–1) for a loading bar if needed.
//
//  Does NOT know the narrative order — that belongs to
//  GameFlowController.
// ============================================================

using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MidnightMorgue.Core
{
    public class SceneLoader : MonoBehaviour
    {
        // ── Singleton ──────────────────────────────────────────────

        public static SceneLoader Instance { get; private set; }

        // ── Inspector ──────────────────────────────────────────────

        // Arrastrá el GameObject FadeCanvas (hijo de Services) acá.
        // Son GameObjects distintos así que RequireComponent no aplica.
        [Header("Transition effect")]
        [SerializeField] private FadeTransitionEffect transitionEffect;

        // ── State ──────────────────────────────────────────────────

        // Progress value [0,1] expuesto para una loading bar si hace falta.
        public float LoadProgress { get; private set; }

        // Evita cargas concurrentes (ej: jugador spameando un botón).
        private bool _isLoading;

        // ── Events ─────────────────────────────────────────────────

        /// Se dispara justo antes de que empiece la carga (después del fade-out).
        public event Action<string> OnSceneLoadStarted;

        /// Se dispara después de que la nueva escena está activa y el fade-in terminó.
        public event Action<string> OnSceneLoadFinished;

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

        // ── Public API ─────────────────────────────────────────────

        /// <summary>
        /// Carga una escena por nombre. Usá las constantes de SceneID.
        /// Se puede llamar desde cualquier MonoBehaviour sin await.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (_isLoading)
            {
                Debug.LogWarning($"[SceneLoader] Ya está cargando — pedido de '{sceneName}' ignorado.");
                return;
            }

            _ = LoadSceneAsync(sceneName);
        }

        // ── Private core ───────────────────────────────────────────

        private async Task LoadSceneAsync(string sceneName)
        {
            _isLoading = true;
            LoadProgress = 0f;

            if (transitionEffect != null)
                await transitionEffect.PlayOutAsync();

            // ── AQUÍ SE USA EL PRIMER EVENTO ──────────────────────────────
            // Esto avisa a otros scripts (ej. un AudioManager) que la carga empezó.
            OnSceneLoadStarted?.Invoke(sceneName);

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                LoadProgress = op.progress;
                await Task.Yield();
            }

            LoadProgress = 1f;
            op.allowSceneActivation = true;

            while (!op.isDone) await Task.Yield();

            // ── AQUÍ SE USA EL SEGUNDO EVENTO ─────────────────────────────
            // Esto avisa que la escena ya está activa.
            OnSceneLoadFinished?.Invoke(sceneName);

            if (transitionEffect != null)
                await transitionEffect.PlayInAsync();

            _isLoading = false;
        }
        /// <summary>
        /// Útil para el primer arranque del juego o entradas manuales.
        /// </summary>
        public async Task TriggerInitialFadeIn()
        {
            if (transitionEffect != null)
            {
                // Aseguramos que el efecto empiece totalmente negro
                // (Esto evita el "parpadeo" donde se ve la escena un milisegundo)
                // Necesitarás un método público en FadeTransitionEffect o hacerlo via Interface
                await transitionEffect.PlayInAsync();
            }
        }
    }
}