namespace Minesweeper.Second.Protocol
{
    // 클라이언트가 바라보는 서버의 표면.
    // 클라이언트는 이 인터페이스와 Protocol 메시지만으로 동작해야 하며,
    // 구현체(인프로세스 Gateway, 향후 네트워크 클라이언트 등)는 교체 가능하다.
    public interface IMinesweeperServer
    {
        void Subscribe(IMinesweeperResponseListener listener);
        void Unsubscribe(IMinesweeperResponseListener listener);
        void SubmitRequest(MinesweeperRequest request);
    }
}
