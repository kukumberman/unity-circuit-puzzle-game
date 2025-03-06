using System;
using Game.UI.Hud;
using UnityEngine;

namespace CircuitPuzzleProject.UI
{
    public sealed class MainMenuHudViewUGUI : BaseHudWithModel<MainMenuHudModel>, IMainMenuHudView
    {
        public event Action<string> OnLevelButtonClicked;

        [SerializeField]
        private LevelSelectionItemView _levelItemPrefab;

        [SerializeField]
        private RectTransform _levelsParentContainer;

        private LevelSelectionItemView[] _items;

        protected override void OnEnable()
        {
            //
        }

        protected override void OnDisable()
        {
            //
        }

        protected override void OnApplyModel(MainMenuHudModel model)
        {
            _levelsParentContainer.DestroyChildrens();

            _items = new LevelSelectionItemView[model.LevelModels.Length];

            for (int i = 0; i < model.LevelModels.Length; i++)
            {
                var item = Instantiate(_levelItemPrefab, _levelsParentContainer);
                item.Model = model.LevelModels[i];
                item.OnButtonClicked += Item_OnButtonClicked;
                _items[i] = item;
            }
        }

        protected override void OnModelChanged(MainMenuHudModel model)
        {
            //
        }

        private void Item_OnButtonClicked(LevelSelectionItemView sender)
        {
            OnLevelButtonClicked.SafeInvoke(sender.Id);
        }
    }
}
