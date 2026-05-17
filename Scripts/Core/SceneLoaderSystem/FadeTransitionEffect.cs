

using System.Threading.Tasks;
using UnityEngine;

namespace MidnightMorgue.Core
{
    [RequireComponent(typeof(CanvasGroup))]
    public class FadeTransitionEffect : MonoBehaviour, ISceneTransitionEffect
    {
        [Header("Timing")]
        [SerializeField][Range(0.1f, 2f)] private float fadeDurationSecs = 0.6f;

        // Obtenidos en Awake — no necesitan SerializeField
        private CanvasGroup _canvasGroup;
        private Canvas _canvas;

        // ── Unity lifecycle ────────────────────────────────────────

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            _canvas = GetComponent<Canvas>();

            // IMPORTANTE: Empezar en OPACO (1) para cubrir la carga inicial
            SetAlpha(1f);
            _canvas.enabled = true;
        }

        // ── ISceneTransitionEffect ─────────────────────────────────

        /// Fade OUT: la escena actual desaparece (transparente → opaco)
        public async Task PlayOutAsync()
        {
            _canvas.enabled = true; // Mucho más rápido que SetActive
            await Task.Yield();
            await FadeAsync(from: 0f, to: 1f);
        }

        /// Fade IN: la nueva escena aparece (opaco → transparente)
        public async Task PlayInAsync()
        {
            //  Esto fuerza a que Unity renderice al menos 1–2 frames antes del fade
            await Task.Yield();
            await Task.Yield();

            await FadeAsync(from: 1f, to: 0f);
            _canvas.enabled = false;
        }

        // ── Private helpers ────────────────────────────────────────

        private async Task FadeAsync(float from, float to)
        {
            float elapsed = 0f;
            SetAlpha(from);

            while (elapsed < fadeDurationSecs)
            {
                elapsed += Time.unscaledDeltaTime; // unscaled: funciona con timeScale == 0
                float t = Mathf.Clamp01(elapsed / fadeDurationSecs);
                SetAlpha(Mathf.Lerp(from, to, t));
                await Task.Yield();
            }

            SetAlpha(to);
        }

        private void SetAlpha(float alpha)
        {
            _canvasGroup.alpha = alpha;
            _canvasGroup.blocksRaycasts = alpha > 0f; // bloquea input mientras funde
        }
    }
}