using System.Collections.Generic;
using System.Text.RegularExpressions;
using CircuitPuzzleProject.Core;
using UnityEngine;

public sealed class CircuitLevelParserUtility : MonoBehaviour
{
    [SerializeField]
    private CircuitLevelScriptableObject _outputLevel;

    [SerializeField]
    [TextArea(5, 10)]
    private string _text;

    [ContextMenu(nameof(Parse))]
    private void Parse()
    {
        var level = ParseLevelFromString(_text);
        level.DurationSeconds = _outputLevel.Level?.DurationSeconds ?? 45;
        _outputLevel.EditorOnlySetLevel(level);
    }

    public static CircuitStaticLevel ParseLevelFromString(string multilineText)
    {
        var lines = multilineText.Trim().Split("\n");

        var regex = new Regex(@"([\w-]+)\((.+?)\);");

        var cells = new List<CircuitStaticCell>();

        foreach (var line in lines)
        {
            var matches = regex.Matches(line);

            foreach (Match match in matches)
            {
                var id = match.Groups[1].Value; // First part (e.g., "light-bulb")
                var brackets = match.Groups[2].Value; // Second part (e.g., "2");

                var bracketsSplit = brackets.Split(",");

                var type = (CircuitItemType)int.Parse(bracketsSplit[0]);
                var rotationIndex = bracketsSplit.Length > 1 ? int.Parse(bracketsSplit[1]) : 0;

                cells.Add(
                    new CircuitStaticCell
                    {
                        RotationIndex = rotationIndex,
                        StaticId = id,
                        Type = type,
                    }
                );
            }
        }

        var height = lines.Length;
        var width = cells.Count / height;

        var level = new CircuitStaticLevel()
        {
            Cells = cells.ToArray(),
            Height = height,
            Width = width,
        };

        return level;
    }
}
