using System.Collections.Concurrent;
using System.Collections.Generic;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    public class MinesweeperEngine
    {
        // 게임 시작시 고정되고 변경되지 않는 정적인 데이터
        public MinesweeperData Data { get; private set; }

        // 게임 진행 상황이 실시간으로 변경되는 동적인 데이터
        public MinesweeperRecord Record { get; private set; }

        // 게임 규칙
        private readonly MinesweeperRule _rule = new();

        // 스레드 경계: 메인 스레드(EnqueueInput)와 틱 스레드(UpdateFrame)가 동시에 접근한다.
        private readonly ConcurrentQueue<MinesweeperInput> _inputQueue = new();

        public bool IsGameEnded() => Record.Result != GameResult.None;

        public IReadOnlyList<GameEvent> StartGame(MinesweeperData data)
        {
            Data = data;
            Record = new MinesweeperRecord(data);

            _inputQueue.Clear();

            var gameStartEvent = new GameStartEvent()
            {
                frame = Record.Frame,
                width = data.width,
                height = data.height,
                mineCount = data.mineCount
            };
            return new List<GameEvent>() { gameStartEvent };
        }

        public void EndGame(GameResult result)
        {
            Record.SetResult(result);
        }

        public void EnqueueInput(MinesweeperInput input) => _inputQueue.Enqueue(input);

        public IReadOnlyList<GameEvent> UpdateFrame()
        {
            Record.IncrementFrame();
            var events = new List<GameEvent>();

            // 틱 시작 시점의 개수만큼만 소비한다.
            // 처리 도중 다른 스레드가 넣은 입력은 다음 틱 소속이 되어, 틱별 입력 집합이 확정된다.
            var inputCount = _inputQueue.Count;
            for (var i = 0; i < inputCount && !IsGameEnded(); i++)
            {
                if (!_inputQueue.TryDequeue(out var input))
                    break;

                Record.AddInputHistory(input);
                events.AddRange(_rule.ProcessInput(Record, input));

                if (_rule.IsGameEnded(Record, out var result))
                {
                    EndGame(result);
                    events.Add(new GameEndEvent() { frame = Record.Frame, result = result });
                    break;
                }
            }

            return events;
        }
    }
}
