using System;
using CircuitPuzzleProject.Core;
using Core;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace CircuitPuzzleProject.UI
{
    public sealed class CircuitItemModel : Observable
    {
        public int Index;
        public Sprite Sprite;
        public int RotationIndex;
        public bool IsConnected;
        public CircuitItemType ItemType;

        // Dima: used for debug only
        public CircuitItemScriptableObject Item;
    }

    public sealed class CircuitItemView : BehaviourWithModel<CircuitItemModel>
    {
        private const float kTweenRotationDuration = 0.3f;

        public event Action<CircuitItemView> OnClick;

        [SerializeField]
        private Button _btn;

        [SerializeField]
        private Image _img;

        [SerializeField]
        private GameObject _iconContainer;

        [Header("Props")]
        [SerializeField]
        private Color _colorRed = Color.red;

        [SerializeField]
        private Color _colorGreen = Color.green;

        private Tween _tween;

        private int _lastRotationIndex = -1;

        private string _debugString;

        public int Index => Model.Index;

        protected override void OnEnable()
        {
            _btn.onClick.AddListener(ButtonClickHandler);
        }

        protected override void OnDisable()
        {
            _btn.onClick.RemoveListener(ButtonClickHandler);

            if (_tween != null)
            {
                _tween.Kill();
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (Application.isPlaying && Model.Item != null)
            {
                DrawDebug();
            }
        }
#endif

        protected override void OnApplyModel(CircuitItemModel model)
        {
            if (model == null)
            {
                return;
            }

            UpdateIcon();

            var hidden = Model.ItemType == CircuitItemType.None;

            _btn.enabled = !hidden;

            _img.sprite = model.Sprite;

            _img.gameObject.SetActive(!hidden);

            Rotate(false);
        }

        protected override void OnModelChanged(CircuitItemModel model)
        {
            Rotate(true);

            _img.color = model.IsConnected ? _colorRed : _colorGreen;
        }

        private void UpdateIcon()
        {
            var typeAsString = Model.ItemType.ToString();

            for (int i = 0; i < _iconContainer.transform.childCount; i++)
            {
                var child = _iconContainer.transform.GetChild(i);

                var active = child.name == typeAsString;

                child.gameObject.SetActive(active);
            }
        }

        private void ButtonClickHandler()
        {
            OnClick.SafeInvoke(this);
        }

        private void Rotate(bool useTween)
        {
            if (Model.RotationIndex == _lastRotationIndex)
            {
                return;
            }

#if UNITY_EDITOR
            CreateDebugString();
#endif
            _lastRotationIndex = Model.RotationIndex;

            var angle = Model.RotationIndex * 90f * -1f;
            var rotation = Quaternion.AngleAxis(angle, Vector3.forward);

            if (!useTween)
            {
                _img.rectTransform.rotation = rotation;
                return;
            }

            if (_tween != null)
            {
                _tween.Kill();
            }

            _tween = _img
                .rectTransform.DORotateQuaternion(rotation, kTweenRotationDuration)
                .SetEase(Ease.InOutSine);
        }

        private void CreateDebugString()
        {
            var connections = Model.Item.GetRotatedConnections(Model.RotationIndex);

            var sb = new System.Text.StringBuilder();

            sb.AppendLine(string.Format("{0} ({1})", Model.Index, Model.RotationIndex));

            foreach (var item in connections)
            {
                sb.AppendLine(item.ToString());
            }

            _debugString = sb.ToString();
        }

        private void DrawDebug()
        {
            var origin = transform.position;

            var radius = 1f;

            if (transform is RectTransform rectTransform)
            {
                radius = rectTransform.sizeDelta.magnitude * 0.25f;
            }

            var connections = Model.Item.GetRotatedConnections(Model.RotationIndex);

            for (int i = 0; i < connections.Length; i++)
            {
                var a = connections[i].Start.ToVec3();
                var b = connections[i].End.ToVec3();

                Gizmos.DrawLine(origin + a * radius, origin + b * radius);
            }
#if UNITY_EDITOR
            UnityEditor.Handles.Label(origin, _debugString, GUI.skin.box);
#endif
        }
    }
}

public static class UnityCustomExtensions
{
    public static Vector3 ToVec3(this Vector2Int vector)
    {
        return new Vector3(vector.x, vector.y, 0);
    }
}
