namespace Minesweeper.Second.Protocol
{
    public interface IMinesweeperResponseListener
    {
        void OnAck(MinesweeperAck ack);
        void OnEvent(GameEvent gameEvent);
    }
}
