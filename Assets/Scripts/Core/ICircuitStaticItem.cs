using System;
using System.Collections.Generic;

namespace CircuitPuzzleProject.Core
{
    public enum CircuitItemType
    {
        None = 0,
        Default = 1,
        Bulb = 2,
        BulbPower = 4,
    }

    public interface ICircuitStaticItem
    {
        string Id { get; }

        CircuitConnection[] GetRotatedConnections(int index);
    }

    public sealed class CircuitDynamicCell
    {
        public int Index;
        public bool IsConnected;
        public int RotationIndex;
        public string StaticId;
        public CircuitItemType Type;

        public List<CircuitConnection> AllowedConnections = new();

        public void RotateOnce()
        {
            RotationIndex += 1;

            ClampRotation();
        }

        private void ClampRotation()
        {
            RotationIndex = RotationIndex % 4;
        }
    }

    [Serializable]
    public struct CircuitStaticCell
    {
        public string StaticId;
        public int RotationIndex;
        public CircuitItemType Type;
    }

    public interface ICircuitLevel
    {
        int Width { get; }
        int Height { get; }
        CircuitStaticCell[] Cells { get; }
    }

    [Serializable]
    public sealed class CircuitStaticLevel : ICircuitLevel
    {
        public int DurationSeconds;

        public int Width;
        public int Height;

        public CircuitStaticCell[] Cells;

        int ICircuitLevel.Width => Width;

        int ICircuitLevel.Height => Height;

        CircuitStaticCell[] ICircuitLevel.Cells => Cells;
    }
}
