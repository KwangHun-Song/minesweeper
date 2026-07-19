using System;
using System.Threading.Tasks;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Client.Presenter
{
    public class MinesweeperPresenter
    {
        private readonly MinesweeperClient _client;

        public ClientBoard Board { get; } = new();

        // 이벤트가 보드에 반영된 직후 호출된다. 뷰가 여기에 연출을 연결한다.
        public event Action<GameEvent> EventApplied;

        public MinesweeperPresenter(MinesweeperClient client)
        {
            _client = client;
        }

        // 매 프레임 메인 스레드에서 호출: 수신 버퍼의 이벤트를 순서대로 보드에 반영한다.
        public void Update()
        {
            while (_client.TryDequeueEvent(out var gameEvent))
            {
                Board.Apply(gameEvent);
                EventApplied?.Invoke(gameEvent);
            }
        }

        public Task<MinesweeperAck> RequestAsync(InputType inputType, Point position)
        {
            return _client.RequestAsync(inputType, position);
        }
    }
}
