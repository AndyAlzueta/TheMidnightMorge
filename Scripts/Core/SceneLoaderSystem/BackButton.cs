

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MidnightMorgue.UI
{
    [RequireComponent(typeof(Button))]
    public class BackButton : MonoBehaviour
    {
        [SerializeField] private UnityEvent onBack;

        private void Awake() => GetComponent<Button>().onClick.AddListener(onBack.Invoke);
        private void OnDestroy() => GetComponent<Button>().onClick.RemoveListener(onBack.Invoke);
    }
}