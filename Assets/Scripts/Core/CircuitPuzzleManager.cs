using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CircuitPuzzleProject.Core
{
    public sealed class CircuitPuzzleManager
    {
        public event Action OnChanged;

        private readonly CircuitStaticLevel _level;

        private CircuitDynamicCell[] _cells;

        private Grid2D _grid;
        private CircuitDynamicCell[] _bulbPowerCells;
        private CircuitDynamicCell[] _bulbCells;

        private int _connectedBulbsCount = 0;

        private Dictionary<string, ICircuitStaticItem> _staticItemsMap;

        public IReadOnlyList<CircuitDynamicCell> Cells => _cells;

        public Vector2Int LevelSize => new Vector2Int(_level.Width, _level.Height);

        public int LevelDurationSeconds => _level.DurationSeconds;

        public CircuitPuzzleManager(CircuitStaticLevel level)
        {
            _level = level;

            if (_level.Width * _level.Height != _level.Cells.Length)
            {
                throw new ArgumentException();
            }
        }

        public void LoadStaticData(ICircuitStaticItem[] staticItems)
        {
            _staticItemsMap = staticItems.ToDictionary(x => x.Id, x => x);
        }

        public void Create()
        {
            _grid = new Grid2D(_level.Width, _level.Height);

            _cells = new CircuitDynamicCell[_level.Cells.Length];

            for (int i = 0; i < _cells.Length; i++)
            {
                var staticCell = _level.Cells[i];

                _cells[i] = new CircuitDynamicCell()
                {
                    Index = i,
                    IsConnected = false,
                    RotationIndex = staticCell.RotationIndex,
                    StaticId = staticCell.StaticId,
                    Type = staticCell.Type,
                };
            }

            _bulbPowerCells = _cells.Where(x => x.Type == CircuitItemType.BulbPower).ToArray();

            _bulbCells = _cells.Where(x => x.Type == CircuitItemType.Bulb).ToArray();

            ModifyConnectedState();

            Sync();
        }

        public void Restart()
        {
            Create();
        }

        public void RotateCell(int index)
        {
            var cell = _cells[index];
            cell.RotateOnce();

            ModifyConnectedState();

            OnChanged.SafeInvoke();
        }

        public bool IsCompleted()
        {
            return _connectedBulbsCount == _bulbCells.Length;
        }

        private void Sync()
        {
            OnChanged.SafeInvoke();
        }

        private void ModifyConnectedState()
        {
            ResetConnectedState();

            //Method1();
            Method2();
        }

        private void Method1()
        {
            for (int i = 0; i < _bulbPowerCells.Length; i++)
            {
                TraversePowerBulb(_bulbPowerCells[i]);
            }
        }

        private void Method2()
        {
            var path = new List<CircuitDynamicCell>();

            _connectedBulbsCount = 0;

            foreach (var bulbPower in _bulbPowerCells)
            {
                foreach (var bulb in _bulbCells)
                {
                    path.Clear();

                    var connected = TraversePath(bulbPower, bulb, path);

                    if (connected)
                    {
                        _connectedBulbsCount += 1;
                    }

                    foreach (var cell in path)
                    {
                        cell.IsConnected = true;
                    }
                }
            }
        }

        private void ResetConnectedState()
        {
            for (int i = 0; i < _cells.Length; i++)
            {
                var cell = _cells[i];

                cell.IsConnected = false;
            }
        }

        private bool TraversePath(
            CircuitDynamicCell start,
            CircuitDynamicCell finish,
            List<CircuitDynamicCell> path
        )
        {
            if (start == finish)
            {
                throw new ArgumentException();
            }

            path.Add(start);

            var queue = new Queue<CircuitDynamicCell>();

            queue.Enqueue(start);

            _visitedCells.Clear();

            while (queue.TryDequeue(out var candidate))
            {
                if (candidate == finish)
                {
                    path.Add(finish);

                    return true;
                }

                _visitedCells.Add(candidate.Index);

                var connections = GetConnections(candidate);

                for (int i = 0; i < connections.Count; i++)
                {
                    var connection = connections[i];

                    if (FindCellByConnection(candidate, connection, out var nextCell))
                    {
                        queue.Enqueue(nextCell);
                        _visitedCells.Add(nextCell.Index);

                        path.Add(nextCell);
                    }
                }
            }

            return false;
        }

        private HashSet<int> _visitedCells = new HashSet<int>();

        private bool IsCellVisited(CircuitDynamicCell cell)
        {
            return _visitedCells.Contains(cell.Index);
        }

        private void TraversePowerBulb(CircuitDynamicCell cell)
        {
            cell.IsConnected = true;

            var queue = new Queue<CircuitDynamicCell>();

            queue.Enqueue(cell);

            _visitedCells.Clear();

            while (queue.TryDequeue(out var candidate))
            {
                _visitedCells.Add(candidate.Index);

                var connections = GetConnections(candidate);

                for (int i = 0; i < connections.Count; i++)
                {
                    var connection = connections[i];

                    if (FindCellByConnection(candidate, connection, out var nextCell))
                    {
                        queue.Enqueue(nextCell);
                        _visitedCells.Add(nextCell.Index);

                        nextCell.IsConnected = true;
                    }
                }
            }
        }

        private bool FindCellByConnection(
            CircuitDynamicCell currentCell,
            CircuitConnection connection,
            out CircuitDynamicCell nextCell
        )
        {
            nextCell = null;

            if (connection.Start != Vector2Int.zero)
            {
                if (
                    FindCellAtDirection(currentCell, connection.Start, out nextCell)
                    && !IsCellVisited(nextCell)
                )
                {
                    //Debug.LogWarningFormat(
                    //    "{0} + (START) {1} = {2}",
                    //    currentCell.Index,
                    //    connection.Start,
                    //    nextCell.Index
                    //);

                    return true;
                }
            }

            if (connection.End != Vector2Int.zero)
            {
                if (
                    FindCellAtDirection(currentCell, connection.End, out nextCell)
                    && !IsCellVisited(nextCell)
                )
                {
                    //Debug.LogWarningFormat(
                    //    "{0} + (END) {1} = {2}",
                    //    currentCell.Index,
                    //    connection.End,
                    //    nextCell.Index
                    //);

                    return true;
                }
            }

            return false;
        }

        private bool FindCellAtDirection(
            CircuitDynamicCell currentCell,
            Vector2Int direction,
            out CircuitDynamicCell nextCell
        )
        {
            nextCell = null;

            _grid.IndexToGrid(currentCell.Index, out var x, out var y);

            var neighborPosition = new Vector2Int(x + direction.x, y - direction.y);

            if (!_grid.IsInside(neighborPosition.x, neighborPosition.y))
            {
                return false;
            }

            var neighborIndex = _grid.GridToIndex(neighborPosition.x, neighborPosition.y);

            var neighborCell = _cells[neighborIndex];

            if (CellIsEmpty(neighborCell))
            {
                return false;
            }

            var connections = GetConnections(neighborCell);

            for (int i = 0; i < connections.Count; i++)
            {
                var link = connections[i];

                var xx =
                    link.End == new Vector2Int(direction.x * -1, direction.y) && direction.x != 0;

                var yy =
                    link.End == new Vector2Int(direction.x, direction.y * -1) && direction.y != 0;

                if (xx || yy)
                {
                    nextCell = neighborCell;
                    return true;
                }
            }

            return false;
        }

        private bool CellIsEmpty(CircuitDynamicCell cell)
        {
            return cell.Type == CircuitItemType.None;
        }

        private IList<CircuitConnection> GetConnections(CircuitDynamicCell cell)
        {
            var staticItem = _staticItemsMap[cell.StaticId];
            var connections = staticItem.GetRotatedConnections(cell.RotationIndex);

            return connections;
        }
    }
}
