using System;
using System.Threading;
using CircuitPuzzleProject.Core;
using Core;
using Cysharp.Threading.Tasks;
using Game.Core.UI;
using Game.UI.Hud;
using Injection;
using UnityEngine;

namespace CircuitPuzzleProject.UI
{
    public enum GameplayStateType
    {
        Playing,
        Completed,
        TimeFail,
    }

    public sealed class GameplayHudModel : Observable
    {
        public int RemainingTimeSeconds;
        public GameplayStateType StateType;
        public Vector2Int LevelSize;
        public CircuitItemModel[] CircuitItemModels;
    }

    public interface IGameplayHudView : IHudWithModel<GameplayHudModel>
    {
        event Action OnMenuButtonClicked;
        event Action<int> OnCircuitItemClicked;
        event Action OnRestartButtonClicked;
    }

    public sealed class GameplayHudMediator : Mediator<IGameplayHudView>
    {
        public event Action OnMenuButtonClicked;

        [Inject]
        private CircuitPuzzleManager _puzzleManager;

        [Inject]
        private CircuitPuzzleStaticDataMonoBehaviour _staticData;

        [Inject]
        private CircuitPuzzleStartBehaviour _game;

        private bool _inputBlocked = false;

        private GameplayHudModel _viewModel;

        private CancellationTokenSource _tokenOnDestroy;

        protected override void Show()
        {
            _puzzleManager.OnChanged += PuzzleManager_OnChanged;

            _view.OnMenuButtonClicked += View_OnMenuButtonClicked;
            _view.OnRestartButtonClicked += View_OnRestartButtonClicked;
            _view.OnCircuitItemClicked += View_OnCircuitItemClicked;

            _viewModel = new GameplayHudModel
            {
                LevelSize = _puzzleManager.LevelSize,
                RemainingTimeSeconds = 0,
                CircuitItemModels = new CircuitItemModel[_puzzleManager.Cells.Count],
            };

            PopulateModels();

            _view.Model = _viewModel;

            _tokenOnDestroy = new CancellationTokenSource();

            BeginTimer().Forget();
        }

        protected override void Hide()
        {
            _tokenOnDestroy.Cancel();

            _puzzleManager.OnChanged -= PuzzleManager_OnChanged;

            _view.OnMenuButtonClicked -= View_OnMenuButtonClicked;
            _view.OnRestartButtonClicked -= View_OnRestartButtonClicked;
            _view.OnCircuitItemClicked -= View_OnCircuitItemClicked;
        }

        public void SetState(GameplayStateType state)
        {
            _viewModel.StateType = state;
            _viewModel.SetChanged();
        }

        private void PuzzleManager_OnChanged()
        {
            UpdateModels();
        }

        private void View_OnMenuButtonClicked()
        {
            OnMenuButtonClicked.SafeInvoke();
        }

        private void View_OnRestartButtonClicked()
        {
            _puzzleManager.Restart();

            SetState(GameplayStateType.Playing);

            _inputBlocked = false;

            BeginTimer().Forget();
        }

        private async void View_OnCircuitItemClicked(int index)
        {
            if (_inputBlocked)
            {
                return;
            }

            _puzzleManager.RotateCell(index);

            if (_puzzleManager.IsCompleted())
            {
                _inputBlocked = true;

                Debug.Log("IsCompleted");

                await UniTask.Delay(TimeSpan.FromSeconds(1f), ignoreTimeScale: true);

                SetState(GameplayStateType.Completed);
            }
        }

        private void PopulateModels()
        {
            for (int i = 0; i < _viewModel.CircuitItemModels.Length; i++)
            {
                _viewModel.CircuitItemModels[i] = new CircuitItemModel();
            }

            UpdateModels();
        }

        private void UpdateModels()
        {
            for (int i = 0; i < _viewModel.CircuitItemModels.Length; i++)
            {
                var model = _viewModel.CircuitItemModels[i];

                var cell = _puzzleManager.Cells[i];

                model.Index = i;
                model.IsConnected = cell.IsConnected;
                model.RotationIndex = cell.RotationIndex;
                model.Sprite = _staticData.GetItemSprite(cell.StaticId);
                model.Item = _staticData.GetItem(cell.StaticId);
                model.ItemType = cell.Type;

                model.SetChanged();
            }
        }

        private async UniTask BeginTimer()
        {
            var seconds = _game.OverrideLevelDuration
                ? _game.CustomLevelDurationSeconds
                : _puzzleManager.LevelDurationSeconds;

            _viewModel.RemainingTimeSeconds = seconds + 1;

            while (_viewModel.RemainingTimeSeconds > 0)
            {
                if (
                    _tokenOnDestroy.Token.IsCancellationRequested
                    || Application.exitCancellationToken.IsCancellationRequested
                )
                {
                    return;
                }

                _viewModel.RemainingTimeSeconds -= 1;
                _viewModel.SetChanged();
                // Dima: sometimes line above produces exception when user exits from playmode, idk why
                // MissingReferenceException: The object of type 'GameObject' has been destroyed but you are still trying to access it.
                // Your script should either check if it is null or you should not destroy the object.

                await UniTask.Delay(TimeSpan.FromSeconds(1), ignoreTimeScale: true);

                if (_puzzleManager.IsCompleted())
                {
                    break;
                }
            }

            if (!_puzzleManager.IsCompleted())
            {
                SetState(GameplayStateType.TimeFail);
            }
        }
    }
}
