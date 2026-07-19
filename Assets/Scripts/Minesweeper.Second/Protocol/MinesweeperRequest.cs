using System;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Protocol
{
    [Serializable]
    public class MinesweeperRequest
    {
        public long requestId;
        public InputType inputType;
        public Point position;
    }
}
