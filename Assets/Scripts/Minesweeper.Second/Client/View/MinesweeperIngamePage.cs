using UnityEngine;

namespace Minesweeper.Second.Client.View
{
    // Bootstrap을 소유하는 호스트.
    // 매 프레임 이벤트 펌프를 돌리고, 파괴 시 서버 틱 스레드를 정리한다.
    public class MinesweeperIngamePage : MonoBehaviour
    {
        [SerializeField] private MinesweeperView _minesweeperView;
        [SerializeField] private Difficulty _startingDifficulty = Difficulty.Easy;

        private MinesweeperBootstrap _bootstrap;
        private Difficulty _difficultyCache;
        private int _seedCache;

        private void Start()
        {
            StartGame(_startingDifficulty);
        }

        private void Update()
        {
            _bootstrap?.Update();
        }

        private void OnDestroy()
        {
            _bootstrap?.Dispose();
            _bootstrap = null;
        }

        public void StartGame(Difficulty difficulty, int? seed = null)
        {
            _bootstrap?.Dispose();

            var (width, height, mineCount) = Constants.GetBoardSetting(difficulty);
            _difficultyCache = difficulty;
            _seedCache = seed ?? Random.Range(0, int.MaxValue);

            _bootstrap = new MinesweeperBootstrap();
            // 순서 중요: GameStartEvent가 펌프되기 전에 View가 구독을 마쳐야 한다.
            _minesweeperView.Initialize(_bootstrap.Presenter);
            _bootstrap.Start(width, height, mineCount, _seedCache);
        }

        #region Events (버튼용)

        public void OnClickStartEasyGame() => StartGame(Difficulty.Easy);
        public void OnClickStartMediumGame() => StartGame(Difficulty.Medium);
        public void OnClickStartHardGame() => StartGame(Difficulty.Hard);

        // 같은 난이도, 같은 시드로 재시작
        public void OnClickRestartGame() => StartGame(_difficultyCache, _seedCache);

        // 같은 난이도, 새 시드로 시작
        public void OnClickNewGame() => StartGame(_difficultyCache);

        #endregion
    }
}
