using System;

namespace Minesweeper.Second.Protocol
{
    [Serializable]
    public class MinesweeperAck
    {
        public long requestId;
        public bool isSuccess;
        public RejectReason rejectReason;
    }
}
