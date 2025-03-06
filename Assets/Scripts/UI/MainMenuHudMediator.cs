using System;
using CircuitPuzzleProject.States;
using Core;
using Game.Core.UI;
using Game.States;
using Game.UI.Hud;
using Injection;

namespace CircuitPuzzleProject.UI
{
    public sealed class MainMenuHudModel : Observable
    {
        public LevelSelectionItemModel[] LevelModels;
    }

    public interface IMainMenuHudView : IHudWithModel<MainMenuHudModel>
    {
        event Action<string> OnLevelButtonClicked;
    }

    public sealed class MainMenuHudMediator : Mediator<IMainMenuHudView>
    {
        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private CircuitPuzzleStaticDataMonoBehaviour _staticData;

        private MainMenuHudModel _viewModel;

        protected override void Show()
        {
            _view.OnLevelButtonClicked += View_OnLevelButtonClicked;

            _viewModel = new MainMenuHudModel
            {
                LevelModels = new LevelSelectionItemModel[_staticData.Levels.Count],
            };

            PopulateLevelModels();

            _view.Model = _viewModel;
        }

        protected override void Hide()
        {
            _view.OnLevelButtonClicked -= View_OnLevelButtonClicked;
        }

        private void View_OnLevelButtonClicked(string id)
        {
            _gameStateManager.SwitchToState(new CircuitPuzzleGameplayState(id));
        }

        private void PopulateLevelModels()
        {
            for (int i = 0; i < _staticData.Levels.Count; i++)
            {
                var level = _staticData.Levels[i];

                _viewModel.LevelModels[i] = new LevelSelectionItemModel
                {
                    Id = level.Id,
                    Text = string.Format("{0}", i + 1),
                };
            }
        }
    }
}
