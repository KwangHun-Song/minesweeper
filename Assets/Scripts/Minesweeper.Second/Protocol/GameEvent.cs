using System;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Protocol
{
    [Serializable]
    public abstract class GameEvent
    {
        public int frame;
    }

    [Serializable]
    public sealed class GameStartEvent : GameEvent
    {
        public int width;
        public int height;
        public int mineCount;
    }

    [Serializable]
    public sealed class GameEndEvent : GameEvent
    {
        public GameResult result;
    }

    [Serializable]
    public sealed class CellRevealedEvent : GameEvent
    {
        public Point position;
        public int adjacentMineCount;
        public bool isMine;
    }

    [Serializable]
    public sealed class CellStateChangedEvent : GameEvent
    {
        public Point position;
        public CellState state;
    }
}
