using System;
using UnityEngine;

namespace Minesweeper.First
{
    public enum CellType { Empty, Mine }
    public enum CellState { Hidden, Revealed, Flagged, Questioned }

    [Serializable]
    public class Cell
    {
        public Vector2Int Coordinate { get; }

        public CellType Type { get; private set; }
        public CellState State { get; private set; } = CellState.Hidden;
        public int MineCount { get; private set; }

        public Cell[] AdjacentCells { get; private set; }

        public Cell(Vector2Int coordinate, CellType type) => (Coordinate, Type) = (coordinate, type);

        public void SetMineCount(int mineCount) => MineCount = mineCount;
        public void SetAdjacentCells(Cell[] adjacentCells) => AdjacentCells = adjacentCells;

        public void Reveal() => State = CellState.Revealed;
        public void Flag() => State = CellState.Flagged;
        public void Unflag() => State = CellState.Hidden;
        public void Question() => State = CellState.Questioned;
        public void Unquestion() => State = CellState.Hidden;
    }
}
