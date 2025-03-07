using CircuitPuzzleProject.Enums;
using CircuitPuzzleProject.States;
using Game;
using UnityEngine;

namespace CircuitPuzzleProject
{
    public sealed class CircuitPuzzleStartBehaviour : MonoBehaviour
    {
        [SerializeField]
        private GameStartBehaviour _gameStart;

        [SerializeField]
        private bool _overrideInitialState;

        [SerializeField]
        private StateType _initialState;

        public CircuitLevelScriptableObject StarupLevel;

        [SerializeField]
        private bool _overrideLevelDuration;

        public int CustomLevelDurationSeconds;

        public bool OverrideInitialState => Application.isEditor ? _overrideInitialState : false;

        public StateType InitialState => _initialState;

        public bool OverrideLevelDuration => Application.isEditor ? _overrideLevelDuration : false;

        private void Awake()
        {
            _gameStart.InitialStateFunc = () =>
            {
                return new CircuitPuzzleInitializeState();
            };
        }
    }
}
