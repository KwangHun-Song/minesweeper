using System;

namespace Minesweeper.Second.Server.Engine
{
    [Serializable]
    public class MinesweeperData
    {
        public int width;
        public int height;
        public int mineCount;
        public int seed;
    }
}
