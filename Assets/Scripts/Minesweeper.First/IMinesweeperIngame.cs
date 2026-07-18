using System.Collections.Generic;
using UnityEngine;

namespace Minesweeper.First
{
    public interface IMinesweeperIngame : IIngame
    {
        int Width { get; }
        int Height { get; }
        int MineCount { get; }

        Dictionary<Vector2Int, Cell> Board { get; }
        IList<IMinesweeperListener> Listeners { get; }

        void InputCell(Input input);
    }
}
