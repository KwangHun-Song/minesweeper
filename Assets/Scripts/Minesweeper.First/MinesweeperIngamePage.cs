using UnityEngine;
using Cysharp.Threading.Tasks;

namespace Minesweeper.First
{
    public enum Difficulty { Easy, Medium, Hard }
    public enum GameResult { Win, Lose }

    public class MinesweeperIngamePage : MonoBehaviour
    {
        [SerializeField] private MinesweeperView _minesweeperView;

        private IMinesweeperIngame _minesweeper;
        private Difficulty _difficultyCache = Difficulty.Easy;
        private int _seedCache = 0;

        public void StartGame(Difficulty difficulty, int? seed = null)
        {
            if (_minesweeper != null)
            {
                EndGame(GameResult.Lose);
            }

            var width = _difficultyCache switch
            {
                Difficulty.Easy => Constants.EasyWidth,
                Difficulty.Medium => Constants.MediumWidth,
                Difficulty.Hard => Constants.HardWidth,
                _ => throw new System.ArgumentException("Invalid difficulty"),
            };

            var height = _difficultyCache switch
            {
                Difficulty.Easy => Constants.EasyHeight,
                Difficulty.Medium => Constants.MediumHeight,
                Difficulty.Hard => Constants.HardHeight,
                _ => throw new System.ArgumentException("Invalid difficulty"),
            };

            var mineCount = _difficultyCache switch
            {
                Difficulty.Easy => Constants.EasyMineCount,
                Difficulty.Medium => Constants.MediumMineCount,
                Difficulty.Hard => Constants.HardMineCount,
                _ => throw new System.ArgumentException("Invalid difficulty"),
            };
            
            seed ??= Random.Range(0, int.MaxValue);

            _minesweeper = new Minesweeper(width, height, mineCount, seed.Value);
            _minesweeper.StartGame();
            _minesweeperView.Initialize(_minesweeper);

            _difficultyCache = difficulty;
            _seedCache = seed.Value;

            WaitAndEndGameAsync().Forget();
        }

        public void EndGame(GameResult result)
        {
            _minesweeper.EndGame(result);
            _minesweeper = null;
        }

        private async UniTask WaitAndEndGameAsync()
        {
            var result = await _minesweeper.WaitUntilGameEnded();
            _minesweeperView.EndGame(result);
        }

        #region Events

        public void OnClickStartEasyGame() => StartGame(Difficulty.Easy);
        public void OnClickStartMediumGame() => StartGame(Difficulty.Medium);
        public void OnClickStartHardGame() => StartGame(Difficulty.Hard);

        public void OnClickRestartGame() => StartGame(_difficultyCache, _seedCache);

        #endregion
    }
}