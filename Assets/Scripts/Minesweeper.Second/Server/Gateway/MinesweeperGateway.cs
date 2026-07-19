using System.Collections.Generic;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Server.Engine;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Gateway
{
    public class MinesweeperGateway : IMinesweeperServer
    {
        private readonly MinesweeperEngine _engine;
        private readonly List<IMinesweeperResponseListener> _listeners = new();

        public MinesweeperGateway(MinesweeperEngine engine) => _engine = engine;

        // 게이트웨이에 구독해야 이벤트를 받을 수 있다.
        public void Subscribe(IMinesweeperResponseListener listener) => _listeners.Add(listener);
        public void Unsubscribe(IMinesweeperResponseListener listener) => _listeners.Remove(listener);

        // Request를 받아서 검증 후 엔진에 전달하는 함수
        public void SubmitRequest(MinesweeperRequest request)
        {
            var reason = ValidateRequest(request);
            PublishAck(new MinesweeperAck
            {
                requestId = request.requestId,
                isSuccess = reason == RejectReason.None,
                rejectReason = reason
            });

            if (reason is not RejectReason.None)
                return;

            _engine.EnqueueInput(new MinesweeperInput
            {
                inputType = request.inputType,
                position = request.position
            });
        }

        // 게이트웨이를 통해 엔진을 구동
        public void StartGame(MinesweeperData data)
        {
            var events = _engine.StartGame(data);
            PublishEvents(events);
        }

        // 게이트웨이를 통해 엔진을 업데이트
        public void UpdateFrame()
        {
            var events = _engine.UpdateFrame();
            PublishEvents(events);
        }

        private RejectReason ValidateRequest(MinesweeperRequest request)
        {
            if (_engine.IsGameEnded())
                return RejectReason.InvalidGameState;

            if (!IsValidPosition(request.position))
                return RejectReason.InvalidPosition;

            return RejectReason.None;
        }

        private bool IsValidPosition(Point position)
        {
            if (position.x < 0 || position.x >= _engine.Data.width)
                return false;

            if (position.y < 0 || position.y >= _engine.Data.height)
                return false;

            return true;
        }

        private void PublishAck(MinesweeperAck ack)
        {
            _listeners.ForEach(listener => listener.OnAck(ack));
        }

        private void PublishEvents(IEnumerable<GameEvent> events)
        {
            events.ForEach(gameEvent =>
            {
                _listeners.ForEach(listener => listener.OnEvent(gameEvent));
            });
        }
    }
}
