using CircuitPuzzleProject.Enums;
using Game.Enums;
using Game.Managers;
using Game.States;
using Injection;
using UnityEngine;

namespace CircuitPuzzleProject.States
{
    public sealed class CircuitPuzzleInitializeState : GameState
    {
        [Inject]
        private CircuitPuzzleStartBehaviour _game;

        [Inject]
        private Context _context;

        [Inject]
        private GameStateManager _gameStateManager;

        public override void Initialize()
        {
            var hudManagerContainer = new HudManagerContainer()
            {
                UGUI = _context.GetByName("HudManager_UGUI") as HudManager,
                UITK = _context.GetByName("HudManager_UITK") as HudManager,
                Active = null,
            };

            hudManagerContainer.Active = hudManagerContainer.UGUI;
            hudManagerContainer.Active.Orientation = HudOrientation.Default;

            _context.Install(hudManagerContainer);
            _context.Install(hudManagerContainer.Active);

            _context.ApplyInstall();

            var nextState = GetNextState();
            _gameStateManager.SwitchToState(nextState);
        }

        public override void Dispose()
        {
            //
        }

        private GameState GetNextState()
        {
            if (!_game.OverrideInitialState)
            {
                return new CircuitPuzzleMainMenuState();
            }

            switch (_game.InitialState)
            {
                case StateType.MainMenu:
                    return new CircuitPuzzleMainMenuState();
                case StateType.Gameplay:
                    return new CircuitPuzzleGameplayState(_game.StarupLevel.Id);
                default:
                    Debug.LogWarning(
                        $"Initial switch for state [{_game.InitialState}] is not implemented"
                    );
                    return new CircuitPuzzleMainMenuState();
            }
        }
    }
}
