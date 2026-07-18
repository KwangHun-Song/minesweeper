using Cysharp.Threading.Tasks;

namespace Minesweeper.First
{
    public interface IIngame
    {
        void StartGame();
        void EndGame(GameResult result);
        UniTask<GameResult> WaitUntilGameEnded();
        bool IsGameEnded();
        bool IsCleared();
        bool IsFailed();
    }
}
