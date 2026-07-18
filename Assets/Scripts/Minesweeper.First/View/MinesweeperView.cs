using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utility;

namespace Minesweeper.First
{
    public class MinesweeperView : MonoBehaviour, IMinesweeperListener, ICellClickListener
    {
        [SerializeField] private CellView _cellViewPrefab;
        [SerializeField] private GameObject _gameClearPanel;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private TextMeshProUGUI _remainingMineCountText;
        [SerializeField] private GridLayoutGroup _cellGrid;
        [SerializeField] private RectTransform _cellGridRoot;

        private IMinesweeperIngame _minesweeper;
        private CellView[] _cellViews;

        public void Initialize(IMinesweeperIngame minesweeper)
        {
            Reset();

            _minesweeper = minesweeper;
            _cellViews = CreateCellViews(minesweeper);
            _minesweeper.Listeners.Add(this);
            UpdateCellGrid();

            Refresh();
        }

        public void Reset()
        {
            _minesweeper?.Listeners.Remove(this);

            _gameClearPanel.SetActive(false);
            _gameOverPanel.SetActive(false);

            _cellViews?.ForEach(cellView => Destroy(cellView.gameObject));
            _cellViews = null;

            _minesweeper = null;
        }

        public void Refresh()
        {
            _cellViews.ForEach(cellView => cellView.Refresh());

            var revealedMineCount = _cellViews.Count(cellView => cellView.Cell.State == CellState.Revealed && cellView.Cell.Type == CellType.Mine);
            var flaggedCellCount = _cellViews.Count(cellView => cellView.Cell.State == CellState.Flagged);
            var mineCount = _minesweeper.Board.Values.Count(cell => cell.Type == CellType.Mine);
            var remainingMineCount = mineCount - revealedMineCount - flaggedCellCount;
            _remainingMineCountText.text = remainingMineCount.ToString();
        }

        public void EndGame(GameResult result)
        {
            if (result == GameResult.Win)
            {
                _gameClearPanel.SetActive(true);
            }
            else if (result == GameResult.Lose)
            {
                _gameOverPanel.SetActive(true);
            }
        }

        private CellView[] CreateCellViews(IMinesweeperIngame minesweeper)
        {
            return minesweeper.Board.Values.Select(cell =>
            {
                var cellView = Instantiate(_cellViewPrefab, _cellGridRoot);
                cellView.Initialize(cell, this);

                return cellView;
            }).ToArray();
        }

        private void UpdateCellGrid()
        {
            var cellSize = _cellGridRoot.rect.width / _minesweeper.Width;
            _cellGrid.cellSize = new Vector2(cellSize, cellSize);
        }

        #region IMinesweeperListener

        public void OnEndInput()
        {
            Refresh();
        }

        #endregion
        #region ICellClickListener

        public void OnCellClick(CellView cellView)
        {
            if (cellView.Cell.State is not CellState.Hidden)
                return;

            _minesweeper.InputCell(new Input(cellView.Cell.Coordinate, InputType.Reveal));
        }

        // Hidden -> Flagged -> Questioned -> Hidden
        public void OnCellRightClick(CellView cellView)
        {
            switch (cellView.Cell.State)
            {
                case CellState.Hidden:
                    _minesweeper.InputCell(new Input(cellView.Cell.Coordinate, InputType.Flag));
                    break;
                case CellState.Flagged:
                    _minesweeper.InputCell(new Input(cellView.Cell.Coordinate, InputType.Question));
                    break;
                case CellState.Questioned:
                    _minesweeper.InputCell(new Input(cellView.Cell.Coordinate, InputType.Unquestion));
                    break;
            }
        }

        public void OnCellMiddleClick(CellView cellView)
        {
            if (cellView.Cell.State is not CellState.Revealed)
                return;

            _minesweeper.InputCell(new Input(cellView.Cell.Coordinate, InputType.RevealAroundNumber));
        }

        #endregion
    }
}
