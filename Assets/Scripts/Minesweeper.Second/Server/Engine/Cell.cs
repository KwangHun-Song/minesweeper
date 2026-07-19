using System.Linq;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    public class Cell
    {
        // 생성자에서 설정되는 값
        public readonly int x;
        public readonly int y;
        public readonly bool isMine;

        // 초기화 시 설정되는 값
        public Cell[] AdjacentCells { get; private set; }
        public int AdjacentMineCount { get; private set; }

        // 게임 중 사용되는 내용
        public CellState State { get; private set; }

        public Point Position => new Point(x, y);

        public Cell(int x, int y, bool isMine)
        {
            this.x = x;
            this.y = y;
            this.isMine = isMine;
        }

        public void Initialize(Cell[] adjacentCells)
        {
            State = CellState.Hidden;
            AdjacentCells = adjacentCells;
            AdjacentMineCount = adjacentCells.Count(cell => cell.isMine);
        }

        public void SetState(CellState state)
        {
            State = state;
        }
    }
}
