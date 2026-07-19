using System;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    [Serializable]
    public class MinesweeperInput
    {
        public InputType inputType;
        public Point position;
    }
}
