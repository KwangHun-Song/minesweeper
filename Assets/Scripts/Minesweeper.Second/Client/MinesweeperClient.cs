using System.Collections.Concurrent;
using System.Threading.Tasks;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Client
{
    // 서버와의 통신을 담당하는 클라이언트.
    // Protocol(IMinesweeperServer, Request/Ack/Event)만 알고, 서버 구현체는 알지 못한다.
    public class MinesweeperClient : IMinesweeperResponseListener
    {
        private readonly IMinesweeperServer _server;

        private long _nextRequestId;

        // 스레드 경계: Ack는 향후 어느 스레드에서 올지 보장되지 않는다.
        private readonly ConcurrentDictionary<long, TaskCompletionSource<MinesweeperAck>> _pendingRequests = new();

        // 스레드 경계: 이벤트는 서버 틱 스레드에서 쌓이고, 메인 스레드가 TryDequeueEvent로 소비한다.
        private readonly ConcurrentQueue<GameEvent> _receivedEvents = new();

        public MinesweeperClient(IMinesweeperServer server)
        {
            _server = server;
            _server.Subscribe(this);
        }

        // Request를 보내고 Ack를 대기할 수 있는 Task를 반환한다.
        public Task<MinesweeperAck> RequestAsync(InputType inputType, Point position)
        {
            var requestId = ++_nextRequestId;
            var completionSource = new TaskCompletionSource<MinesweeperAck>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingRequests[requestId] = completionSource;

            _server.SubmitRequest(new MinesweeperRequest
            {
                requestId = requestId,
                inputType = inputType,
                position = position,
            });

            return completionSource.Task;
        }

        // 수신 버퍼에서 이벤트를 하나 꺼낸다. 반드시 메인 스레드에서 호출할 것.
        public bool TryDequeueEvent(out GameEvent gameEvent) => _receivedEvents.TryDequeue(out gameEvent);

        void IMinesweeperResponseListener.OnAck(MinesweeperAck ack)
        {
            // 내 요청이 아니면(모르는 requestId) 무시한다.
            if (_pendingRequests.TryRemove(ack.requestId, out var completionSource))
                completionSource.TrySetResult(ack);
        }

        void IMinesweeperResponseListener.OnEvent(GameEvent gameEvent)
        {
            _receivedEvents.Enqueue(gameEvent);
        }
    }
}
