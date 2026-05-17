using MidnightMorgue.Inventory;
using UnityEngine;

namespace MidnightMorgue.UI
{
    public class ItemPreviewStudio : MonoBehaviour
    {
        [Header("Configuración Base")]
        [SerializeField] private int _slotCount = 5;
        [SerializeField] private Vector3 _studioOrigin = new Vector3(0f, 1000f, 0f);
        [SerializeField] private float _slotSpacing = 15f;

        [Header("RenderTexture")]
        [SerializeField] private Vector2Int _rtSize = new Vector2Int(512, 512);

        [Header("Ajustes de Cámara")]
        [SerializeField] private float _camDistance = 4f;
        [SerializeField] private float _orthoSize = 1.2f;

        [Header("Fondo")]
        [SerializeField] private Color _backgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        [SerializeField] private Vector2 _backgroundSize = new Vector2(5f, 5f);

        [Header("Layer")]
        [SerializeField] private int _previewLayerIndex = 6;

        [Header("Rotación y Escala")]
        [SerializeField] private float _rotationSpeed = 60f;
        [SerializeField] private float _globalScaleFactor = 10f;

        private PreviewBooth[] _booths;
        private Material _bgMaterial;

        private class PreviewBooth
        {
            public RenderTexture RT;
            public Transform ModelRoot;
            public GameObject CurrentModel;
            public Camera Cam;
        }

        private void Awake()
        {
            CreateBackgroundMaterial();
            _booths = new PreviewBooth[_slotCount];
            for (int i = 0; i < _slotCount; i++) _booths[i] = BuildBooth(i);
        }

        private void Update()
        {
            foreach (var b in _booths)
                if (b.ModelRoot != null && b.CurrentModel != null)
                    b.ModelRoot.Rotate(Vector3.up, _rotationSpeed * Time.deltaTime, Space.World);
        }

        private void CreateBackgroundMaterial()
        {
            Shader shader = Shader.Find("Unlit/Color") ?? Shader.Find("UI/Default");
            _bgMaterial = new Material(shader) { color = _backgroundColor };
        }

        public void SetItem(int slotIndex, ItemData item)
        {
            if (slotIndex < 0 || slotIndex >= _booths.Length) return;
            var booth = _booths[slotIndex];

            // BUG 3 FIX: nullear CurrentModel ANTES de salir por cualquier rama
            if (booth.CurrentModel != null)
            {
                Destroy(booth.CurrentModel);
                booth.CurrentModel = null;   // ← evita referencia a objeto destruido
            }

            if (item == null || item.PreviewPrefab == null) return;

            var model = Instantiate(item.PreviewPrefab, booth.ModelRoot);
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.Euler(item.PreviewRotationOffset);
            model.transform.localScale = Vector3.one * (_globalScaleFactor * item.PreviewScale);

            if (model.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.useGravity = false; }
            foreach (var c in model.GetComponentsInChildren<Collider>()) c.enabled = false;

            SetLayerRecursive(model, _previewLayerIndex);
            booth.CurrentModel = model;
            booth.Cam?.Render();
        }

        public RenderTexture GetRT(int slotIndex)
            => (slotIndex >= 0 && slotIndex < _booths.Length) ? _booths[slotIndex].RT : null;

        private PreviewBooth BuildBooth(int index)
        {
            var booth = new PreviewBooth();
            Vector3 center = _studioOrigin + Vector3.right * (index * _slotSpacing);

            var studioParent = new GameObject($"Studio_Slot_{index}");
            studioParent.transform.SetParent(transform);
            studioParent.transform.position = center;

            var rootGO = new GameObject("ModelRoot");
            rootGO.transform.SetParent(studioParent.transform);
            rootGO.transform.localPosition = Vector3.zero;
            booth.ModelRoot = rootGO.transform;

            var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            bg.transform.SetParent(studioParent.transform);
            bg.transform.localPosition = new Vector3(0f, 0f, 2f);
            bg.transform.localScale = new Vector3(_backgroundSize.x, _backgroundSize.y, 1f);
            Destroy(bg.GetComponent<Collider>());
            bg.GetComponent<MeshRenderer>().material = _bgMaterial;
            bg.layer = _previewLayerIndex;

            booth.RT = new RenderTexture(_rtSize.x, _rtSize.y, 24, RenderTextureFormat.ARGB32);
            booth.RT.Create();

            var camGO = new GameObject("Studio_Cam");
            camGO.transform.SetParent(studioParent.transform);
            camGO.transform.localPosition = new Vector3(0f, 0f, -_camDistance);
            camGO.transform.LookAt(studioParent.transform.position);

            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = _orthoSize;
            cam.cullingMask = 1 << _previewLayerIndex;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 1f);
            cam.targetTexture = booth.RT;
            booth.Cam = cam;

            return booth;
        }

        private void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform)
                SetLayerRecursive(child.gameObject, layer);
        }
    }
}