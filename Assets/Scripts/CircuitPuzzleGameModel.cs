using Game.Config;
using Game.Domain;
using UnityEngine;

namespace CircuitPuzzleProject
{
    public sealed class CircuitPuzzleGameModel : GameModel
    {
        protected override void PopulateDefaultModel(GameConfig baseConfig)
        {
            if (baseConfig is not CircuitPuzzleGameConfig config)
            {
                Debug.LogWarning(
                    $"[{nameof(CircuitPuzzleGameModel)}] requires [{nameof(GameConfig)}] of type [{nameof(CircuitPuzzleGameConfig)}]"
                );

                return;
            }
        }
    }
}
