using System;
using System.Diagnostics;
using System.Threading;
using Minesweeper.Second.Client.Presenter;
using Minesweeper.Second.Server.Engine;
using Minesweeper.Second.Server.Gateway;

namespace Minesweeper.Second.Client
{
    // 조립 지점(composition root). 서버와 클라이언트 양쪽을 만지는 유일한 곳.
    // 서버 틱은 별도 스레드에서 돌고, 소유자(MonoBehaviour)는 매 프레임 Update()를,
    // 종료 시(OnDestroy) Dispose()를 호출해야 한다.
    public class MinesweeperBootstrap : IDisposable
    {
        private const double TickInterval = 1 / 30.0;

        private readonly MinesweeperGateway _gateway;

        public MinesweeperPresenter Presenter { get; }

        private Thread _updateThread;
        private CancellationTokenSource _cancellation;

        public MinesweeperBootstrap()
        {
            _gateway = new MinesweeperGateway(new MinesweeperEngine());
            Presenter = new MinesweeperPresenter(new MinesweeperClient(_gateway));
        }

        public void Start(int width, int height, int mineCount, int seed)
        {
            _gateway.StartGame(new MinesweeperData { width = width, height = height, mineCount = mineCount, seed = seed });

            _cancellation = new CancellationTokenSource();
            _updateThread = new Thread(() => UpdateLoop(_cancellation.Token))
            {
                IsBackground = true,            // 안전망: 프로세스 종료를 막지 않는다.
                Name = "MinesweeperServerTick",
            };
            _updateThread.Start();
        }

        // 메인 스레드에서 매 프레임 호출: 수신 이벤트를 소비한다.
        public void Update()
        {
            Presenter.Update();
        }

        public void Dispose()
        {
            _cancellation?.Cancel();    // 종료 신호를 보내고
            _updateThread?.Join(1000);  // 진행 중인 틱이 끝날 때까지 대기한다 (최대 1초).
            _cancellation?.Dispose();
            _cancellation = null;
            _updateThread = null;
        }

        private void UpdateLoop(CancellationToken token)
        {
            // 서버는 렌더링과 무관한 자신의 시계를 쓴다.
            var stopwatch = Stopwatch.StartNew();
            long tickCount = 0;

            while (!token.IsCancellationRequested)
            {
                // 다음 틱 예정 시각까지 대기 — 누적 오차(드리프트)가 없는 고정 스케줄.
                var nextTickTime = TimeSpan.FromSeconds((tickCount + 1) * TickInterval);
                var waitTime = nextTickTime - stopwatch.Elapsed;
                if (waitTime > TimeSpan.Zero)
                    Thread.Sleep(waitTime);

                tickCount++;
                _gateway.UpdateFrame();
            }
        }
    }
}
