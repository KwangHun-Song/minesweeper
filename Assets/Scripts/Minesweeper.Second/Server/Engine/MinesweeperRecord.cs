using System.Collections.Generic;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    public class MinesweeperRecord
    {
        public int Frame { get; private set; }
        public Dictionary<Point, Cell> Cells { get; }
        public IList<MinesweeperInput> InputHistory { get; }
        public GameResult Result { get; private set; }

        public MinesweeperRecord(MinesweeperData data)
        {
            Frame = 0;

            Cells = MinesweeperUtility.CreateCells(data);
            InputHistory = new List<MinesweeperInput>();
            Result = GameResult.None;
        }

        public void IncrementFrame()
        {
            Frame++;
        }

        public void AddInputHistory(MinesweeperInput input)
        {
            InputHistory.Add(input);
        }

        public void SetResult(GameResult result)
        {
            Result = result;
        }
    }
}
