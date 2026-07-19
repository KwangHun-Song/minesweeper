using System.Collections.Generic;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Client
{
    // 클라이언트가 보는 셀의 상태. 서버가 이벤트로 알려준 것만 담는다.
    public class ClientCell
    {
        public CellState State { get; set; } = CellState.Hidden;

        // Revealed 이후에만 유효한 값들
        public int AdjacentMineCount { get; set; }
        public bool IsMine { get; set; }
    }

    // 서버 이벤트만으로 재구성하는 클라이언트측 보드 사본.
    // 서버의 Record를 직접 읽지 않는 것이 이 클래스의 존재 이유다.
    public class ClientBoard
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int MineCount { get; private set; }
        public GameResult Result { get; private set; }
        public Dictionary<Point, ClientCell> Cells { get; } = new();

        public void Apply(GameEvent gameEvent)
        {
            switch (gameEvent)
            {
                case GameStartEvent start:
                    ApplyGameStart(start);
                    break;

                case CellRevealedEvent revealed:
                    var revealedCell = Cells[revealed.position];
                    revealedCell.State = CellState.Revealed;
                    revealedCell.AdjacentMineCount = revealed.adjacentMineCount;
                    revealedCell.IsMine = revealed.isMine;
                    break;

                case CellStateChangedEvent stateChanged:
                    Cells[stateChanged.position].State = stateChanged.state;
                    break;

                case GameEndEvent end:
                    Result = end.result;
                    break;
            }
        }

        private void ApplyGameStart(GameStartEvent start)
        {
            Width = start.width;
            Height = start.height;
            MineCount = start.mineCount;
            Result = GameResult.None;

            Cells.Clear();
            for (var x = 0; x < Width; x++)
            {
                for (var y = 0; y < Height; y++)
                {
                    Cells[new Point(x, y)] = new ClientCell();
                }
            }
        }
    }
}
