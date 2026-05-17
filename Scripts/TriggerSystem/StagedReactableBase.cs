using UnityEngine;

namespace MidnightMorgue.Core
{
    public abstract class StagedReactableBase : MonoBehaviour, IStagedReactable
    {
        [Header("Sanidad")]
        [Tooltip("Daño de sanidad al activarse. 0 = sin efecto.")]
        [SerializeField, Range(0f, 50f)] private float _sanityDamage = 0f;

        [Header("Audio")]
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _clipIn;
        [SerializeField] private AudioClip _clipWhile;
        [SerializeField] private AudioClip _clipExit;
        [SerializeField, Range(0f, 1f)] private float _audioVolume = 0.8f;

        // StagedTrigger llama esto — no ApplyIntensity directamente
        public void Activate(int intensity)
        {
            ApplyIntensity(intensity);

            if (_sanityDamage > 0f && SanitySystem.Instance != null)
                SanitySystem.Instance.ApplyDamage(_sanityDamage);
        }

        public abstract void ApplyIntensity(int intensity);
        public abstract void OnExit();

        protected void PlayIn() { if (_audioSource && _clipIn) _audioSource.PlayOneShot(_clipIn, _audioVolume); }
        protected void PlayWhile() { if (_audioSource && _clipWhile) { _audioSource.clip = _clipWhile; _audioSource.loop = true; _audioSource.volume = _audioVolume; _audioSource.Play(); } }
        protected void StopWhile() { if (_audioSource) { _audioSource.loop = false; _audioSource.Stop(); } }
        protected void PlayExit() { if (_audioSource && _clipExit) _audioSource.PlayOneShot(_clipExit, _audioVolume); }
    }
}