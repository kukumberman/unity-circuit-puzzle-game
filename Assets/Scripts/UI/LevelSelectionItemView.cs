using System;
using Core;
using UnityEngine;
using UnityEngine.UI;
using Text = UnityEngine.UI.Text;

namespace CircuitPuzzleProject.UI
{
    public sealed class LevelSelectionItemModel : Observable
    {
        public string Id;
        public string Text;
    }

    public sealed class LevelSelectionItemView : BehaviourWithModel<LevelSelectionItemModel>
    {
        public event Action<LevelSelectionItemView> OnButtonClicked;

        [SerializeField]
        private Text _text;

        [SerializeField]
        private Button _btn;

        public string Id => Model.Id;

        protected override void OnEnable()
        {
            _btn.onClick.AddListener(ButtonClickHandler);
        }

        protected override void OnDisable()
        {
            _btn.onClick.RemoveListener(ButtonClickHandler);
        }

        protected override void OnModelChanged(LevelSelectionItemModel model)
        {
            _text.text = model.Text;
        }

        private void ButtonClickHandler()
        {
            OnButtonClicked.SafeInvoke(this);
        }
    }
}
