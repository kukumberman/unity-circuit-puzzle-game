using System;
using System.Collections.Generic;
using CircuitPuzzleProject.Core;
using UnityEngine;

[CreateAssetMenu(fileName = "", menuName = "SO/" + nameof(CircuitItemScriptableObject))]
public sealed class CircuitItemScriptableObject : ScriptableObject, ICircuitStaticItem
{
    [SerializeField]
    private string _id;

    [SpritePreview]
    [SerializeField]
    private Sprite _sprite;

    [SerializeField]
    private CircuitConnection[] _connections;

    public Sprite Sprite => _sprite;

    string ICircuitStaticItem.Id => _id;

    private IReadOnlyList<CircuitConnection[]> _rotatedConnections = null;

    public CircuitConnection[] GetRotatedConnections(int index)
    {
        if (_rotatedConnections == null)
        {
            const int capacity = 4;

            var list = new List<CircuitConnection[]>
            {
                InludeReversedConnections(_connections),
                null,
                null,
                null,
            };

            for (int i = 1; i < capacity; i++)
            {
                list[i] = RotateConnectionsAlloc(list[i - 1]);
            }

            _rotatedConnections = list;
        }

        return _rotatedConnections[index];
    }

    private static CircuitConnection[] InludeReversedConnections(CircuitConnection[] connections)
    {
        var array = new CircuitConnection[connections.Length * 2];

        var j = 0;

        for (int i = 0; i < connections.Length; i++)
        {
            array[j++] = connections[i];
            array[j++] = connections[i].Reverse();
        }

        return array;
    }

    private static CircuitConnection[] RotateConnectionsAlloc(CircuitConnection[] connections)
    {
        var array = new CircuitConnection[connections.Length];

        for (int i = 0; i < connections.Length; i++)
        {
            var link = new CircuitConnection
            {
                Start = RotateClockwise(connections[i].Start),
                End = RotateClockwise(connections[i].End),
            };

            array[i] = link;
        }

        return array;
    }

    private static Vector2Int RotateClockwise(Vector2Int vector)
    {
        var x = vector.y;
        var y = -vector.x;
        return new Vector2Int(x, y);
    }
}

[Serializable]
public struct CircuitConnection /*: IEquatable<CircuitConnection>*/
{
    public Vector2Int Start;
    public Vector2Int End;

    public CircuitConnection Reverse()
    {
        return new CircuitConnection { Start = End, End = Start };
    }

    public override string ToString()
    {
        return string.Format("{0} {1}", Start, End);
    }

    /*
    public bool Equals(CircuitConnection other)
    {
        if (Start == other.Start && End == other.End)
        {
            return true;
        }

        if (Start == other.End && End == other.Start)
        {
            return true;
        }

        return false;
    }
    */
}
