using UnityEngine;
using UnityEngine.UI;
using MidnightMorgue.Core;

public class SanityBarUI : MonoBehaviour
{
    [SerializeField] private Slider _slider;

    private void Start()
    {
        if (SanitySystem.Instance == null) return;
        SanitySystem.Instance.OnSanityChanged += UpdateUI;
        UpdateUI(SanitySystem.Instance.CurrentSanity);
    }

    private void OnDestroy()
    {
        if (SanitySystem.Instance != null)
            SanitySystem.Instance.OnSanityChanged -= UpdateUI;
    }

    private void UpdateUI(float currentSanity)
    {
        if (_slider == null) return;
        _slider.value = SanitySystem.Instance.NormalizedSanity;
    }
}