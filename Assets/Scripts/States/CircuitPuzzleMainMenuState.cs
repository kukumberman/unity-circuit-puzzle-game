using Game.Managers;
using Game.States;
using Injection;
using CircuitPuzzleProject.UI;

namespace CircuitPuzzleProject.States
{
    public sealed class CircuitPuzzleMainMenuState : GameState
    {
        [Inject]
        private HudManager _hudManager;

        public override void Initialize()
        {
            _hudManager.ShowAdditional<MainMenuHudMediator>();
        }

        public override void Dispose()
        {
            _hudManager.HideAdditional<MainMenuHudMediator>();
        }
    }
}
