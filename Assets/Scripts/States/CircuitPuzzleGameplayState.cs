using System.Linq;
using CircuitPuzzleProject.Core;
using CircuitPuzzleProject.UI;
using Game.Managers;
using Game.States;
using Injection;
using _RootNamespace_.States;

namespace CircuitPuzzleProject.States
{
    public sealed class CircuitPuzzleGameplayState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        [Inject]
        private Context _context;

        [Inject]
        private GameStateManager _gameStateManager;

        [Inject]
        private CircuitPuzzleStaticDataMonoBehaviour _staticData;

        private CircuitPuzzleManager _puzzleManager;

        private GameplayHudMediator _hud;

        private readonly string _levelId;

        public CircuitPuzzleGameplayState(string levelId)
        {
            _levelId = levelId;
        }

        public override void Initialize()
        {
            var level = _staticData.GetLevelById(_levelId);

            _puzzleManager = new CircuitPuzzleManager(level.Level);
            _puzzleManager.LoadStaticData(
                _staticData.Items.Select(x => x as ICircuitStaticItem).ToArray()
            );
            _puzzleManager.Create();

            _context.Install(_puzzleManager);

            _hud = new GameplayHudMediator();
            _hud.OnMenuButtonClicked += Hud_OnMenuButtonClicked;

            _hudManager.ShowAdditional(_hud);

            _hud.SetState(GameplayStateType.Playing);
        }

        public override void Dispose()
        {
            _hud.OnMenuButtonClicked -= Hud_OnMenuButtonClicked;

            _hudManager.HideAdditional<GameplayHudMediator>();
        }

        private void Hud_OnMenuButtonClicked()
        {
            _gameStateManager.SwitchToState(new CircuitPuzzleMainMenuState());
        }
    }
}
