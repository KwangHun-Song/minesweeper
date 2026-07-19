using Minesweeper.Second.Shared;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Minesweeper.Second.Client.View
{
    // 셀 하나의 표시만 담당한다. 게임 상태를 보관하지 않고,
    // Render로 전달받은 ClientCell 스냅샷을 그대로 그린다.
    public class CellView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _image;
        [SerializeField] private Color _hiddenColor;
        [SerializeField] private Color _revealedColor;

        public Point Position { get; private set; }

        private ICellClickListener _cellClickListener;

        public void Initialize(Point position, ICellClickListener cellClickListener)
        {
            Position = position;
            _cellClickListener = cellClickListener;
        }

        private void OnDestroy()
        {
            _cellClickListener = null;
        }

        public void Render(ClientCell cell)
        {
            _text.text = GetText(cell);
            _image.color = GetColor(cell);
        }

        private Color GetColor(ClientCell cell) => cell.State switch
        {
            CellState.Revealed => _revealedColor,
            _ => _hiddenColor,
        };

        private string GetText(ClientCell cell) => cell.State switch
        {
            CellState.Hidden => "",
            CellState.Revealed when cell.IsMine => "X",
            CellState.Revealed when cell.AdjacentMineCount == 0 => "",
            CellState.Revealed => cell.AdjacentMineCount.ToString(),
            CellState.Flagged => "F",
            CellState.Questioned => "?",
            _ => "E", // Error
        };

        public void OnPointerClick(PointerEventData eventData)
        {
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    _cellClickListener?.OnCellClick(this);
                    break;
                case PointerEventData.InputButton.Right:
                    _cellClickListener?.OnCellRightClick(this);
                    break;
                case PointerEventData.InputButton.Middle:
                    _cellClickListener?.OnCellMiddleClick(this);
                    break;
            }
        }
    }
}
