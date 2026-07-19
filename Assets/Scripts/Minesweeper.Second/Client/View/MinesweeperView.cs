using System.Collections.Generic;
using System.Linq;
using Minesweeper.Second.Client.Presenter;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Minesweeper.Second.Client.View
{
    // 이벤트 드리븐 View.
    // Presenter의 EventApplied를 구독해 변경된 셀만 갱신하고,
    // 상태는 오직 ClientBoard(서버 이벤트로 만든 사본)에서만 읽는다.
    public class MinesweeperView : MonoBehaviour, ICellClickListener
    {
        [SerializeField] private CellView _cellViewPrefab;
        [SerializeField] private GameObject _gameClearPanel;
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private TextMeshProUGUI _remainingMineCountText;
        [SerializeField] private GridLayoutGroup _cellGrid;
        [SerializeField] private RectTransform _cellGridRoot;

        private MinesweeperPresenter _presenter;
        private readonly Dictionary<Point, CellView> _cellViews = new();

        public void Initialize(MinesweeperPresenter presenter)
        {
            Reset();

            _presenter = presenter;
            _presenter.EventApplied += OnEventApplied;
        }

        public void Reset()
        {
            if (_presenter != null)
                _presenter.EventApplied -= OnEventApplied;
            _presenter = null;

            _gameClearPanel.SetActive(false);
            _gameOverPanel.SetActive(false);

            foreach (var cellView in _cellViews.Values)
                Destroy(cellView.gameObject);
            _cellViews.Clear();
        }

        private void OnDestroy() => Reset();

        // 이벤트가 보드 사본에 반영된 직후 호출된다. 여기서 필요한 부분만 갱신한다.
        private void OnEventApplied(GameEvent gameEvent)
        {
            switch (gameEvent)
            {
                case GameStartEvent start:
                    BuildBoard(start);
                    break;

                case CellRevealedEvent revealed:
                    RenderCell(revealed.position);
                    UpdateRemainingMineCount();
                    break;

                case CellStateChangedEvent stateChanged:
                    RenderCell(stateChanged.position);
                    UpdateRemainingMineCount();
                    break;

                case GameEndEvent end:
                    _gameClearPanel.SetActive(end.result == GameResult.Win);
                    _gameOverPanel.SetActive(end.result == GameResult.Lose);
                    break;
            }
        }

        private void BuildBoard(GameStartEvent start)
        {
            _gameClearPanel.SetActive(false);
            _gameOverPanel.SetActive(false);

            foreach (var cellView in _cellViews.Values)
                Destroy(cellView.gameObject);
            _cellViews.Clear();

            // 그리드가 보드 폭에 맞게 줄바꿈하도록 강제한다.
            _cellGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            _cellGrid.constraintCount = start.width;
            var cellSize = _cellGridRoot.rect.width / start.width;
            _cellGrid.cellSize = new Vector2(cellSize, cellSize);

            for (var y = 0; y < start.height; y++)
            {
                for (var x = 0; x < start.width; x++)
                {
                    var position = new Point(x, y);
                    var cellView = Instantiate(_cellViewPrefab, _cellGridRoot);
                    cellView.Initialize(position, this);
                    _cellViews[position] = cellView;

                    RenderCell(position);
                }
            }

            UpdateRemainingMineCount();
        }

        private void RenderCell(Point position)
        {
            _cellViews[position].Render(_presenter.Board.Cells[position]);
        }

        private void UpdateRemainingMineCount()
        {
            var cells = _presenter.Board.Cells.Values;
            var flaggedCount = cells.Count(cell => cell.State == CellState.Flagged);
            var revealedMineCount = cells.Count(cell => cell.State == CellState.Revealed && cell.IsMine);
            var remainingMineCount = _presenter.Board.MineCount - flaggedCount - revealedMineCount;
            _remainingMineCountText.text = remainingMineCount.ToString();
        }

        #region ICellClickListener

        public void OnCellClick(CellView cellView)
        {
            if (GetState(cellView) is not CellState.Hidden)
                return;

            SendRequest(InputType.Reveal, cellView.Position);
        }

        // Hidden -> Flagged -> Questioned -> Hidden
        public void OnCellRightClick(CellView cellView)
        {
            switch (GetState(cellView))
            {
                case CellState.Hidden:
                    SendRequest(InputType.Flag, cellView.Position);
                    break;
                case CellState.Flagged:
                    SendRequest(InputType.Question, cellView.Position);
                    break;
                case CellState.Questioned:
                    SendRequest(InputType.Reset, cellView.Position);
                    break;
            }
        }

        public void OnCellMiddleClick(CellView cellView)
        {
            if (GetState(cellView) is not CellState.Revealed)
                return;

            SendRequest(InputType.RevealAround, cellView.Position);
        }

        #endregion

        private CellState GetState(CellView cellView) => _presenter.Board.Cells[cellView.Position].State;

        private async void SendRequest(InputType inputType, Point position)
        {
            var ack = await _presenter.RequestAsync(inputType, position);
            if (!ack.isSuccess)
                Debug.Log($"요청 거부: {ack.rejectReason} ({inputType} {position.x},{position.y})");
        }
    }
}
