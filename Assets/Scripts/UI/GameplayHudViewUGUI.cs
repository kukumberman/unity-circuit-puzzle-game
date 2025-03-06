using System;
using Game.UI.Hud;
using UnityEngine;
using UnityEngine.UI;
using Text = UnityEngine.UI.Text;

namespace CircuitPuzzleProject.UI
{
    public sealed class GameplayHudViewUGUI : BaseHudWithModel<GameplayHudModel>, IGameplayHudView
    {
        public event Action OnMenuButtonClicked;
        public event Action<int> OnCircuitItemClicked;
        public event Action OnRestartButtonClicked;

        [SerializeField]
        private Button _btnMenu;

        [SerializeField]
        private Text _txtTimer;

        [SerializeField]
        private GridLayoutGroup _grid;

        [SerializeField]
        private CircuitItemView _circuitItemPrefab;

        [SerializeField]
        private GameObject _popup;

        [SerializeField]
        private GameObject _popupSuccess,
            _popupFailure;

        [SerializeField]
        private Button _btnRestart;

        protected override void OnEnable()
        {
            _btnMenu.onClick.AddListener(ButtonMenuClickHandler);
            _btnRestart.onClick.AddListener(ButtonRestartClickHandler);
        }

        protected override void OnDisable()
        {
            _btnMenu.onClick.RemoveListener(ButtonMenuClickHandler);
            _btnRestart.onClick.RemoveListener(ButtonRestartClickHandler);
        }

        protected override void OnApplyModel(GameplayHudModel model)
        {
            _grid.transform.DestroyChildrens();

            _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _grid.constraintCount = model.LevelSize.x;

            for (int i = 0; i < model.CircuitItemModels.Length; i++)
            {
                var item = Instantiate(_circuitItemPrefab, _grid.transform);
                item.OnClick += Item_OnClick;
                item.Model = model.CircuitItemModels[i];
            }
        }

        protected override void OnModelChanged(GameplayHudModel model)
        {
            _popup.SetActive(model.StateType != GameplayStateType.Playing);
            _popupSuccess.SetActive(model.StateType == GameplayStateType.Completed);
            _popupFailure.SetActive(model.StateType == GameplayStateType.TimeFail);

            TimeSpan ts = TimeSpan.FromSeconds(model.RemainingTimeSeconds);
            _txtTimer.text = string.Format("{0:D2}:{1:D2}", ts.Minutes, ts.Seconds);
        }

        private void ButtonMenuClickHandler()
        {
            OnMenuButtonClicked.SafeInvoke();
        }

        private void ButtonRestartClickHandler()
        {
            OnRestartButtonClicked.SafeInvoke();
        }

        private void Item_OnClick(CircuitItemView sender)
        {
            OnCircuitItemClicked.SafeInvoke(sender.Index);
        }
    }
}
