using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Minesweeper.First
{
    public class CellView : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private Cell _cell;
        [SerializeField] private TMP_Text _text;
        [SerializeField] private Image _image;
        [SerializeField] private Color _hiddenColor;
        [SerializeField] private Color _revealedColor;

        public Cell Cell => _cell;
        private ICellClickListener _cellClickListener;

        public void Initialize(Cell cell, ICellClickListener cellClickListener)
        {
            _cell = cell;
            _cellClickListener = cellClickListener;
        }

        private void OnDestroy()
        {
            _cell = null;
            _cellClickListener = null;
        }

        public void Refresh()
        {
            _text.text = GetCurrentText();
            _image.color = GetCurrentColor();
        }

        private Color GetCurrentColor() => _cell.State switch
        {
            CellState.Revealed => _revealedColor,
            _ => _hiddenColor,
        };

        private string GetCurrentText() => _cell.State switch
        {
            CellState.Hidden => "",
            CellState.Revealed when _cell.Type == CellType.Mine => "X",
            CellState.Revealed when _cell.MineCount == 0 => "",
            CellState.Revealed => _cell.MineCount.ToString(),
            CellState.Flagged => "F",
            CellState.Questioned => "?",
            _ => "E",// Error
        };

        public void OnPointerClick(PointerEventData eventData)
        {
            switch (eventData.button)
            {
                case PointerEventData.InputButton.Left:
                    _cellClickListener.OnCellClick(this);
                    break;
                case PointerEventData.InputButton.Right:
                    _cellClickListener.OnCellRightClick(this);
                    break;
                case PointerEventData.InputButton.Middle:
                    _cellClickListener.OnCellMiddleClick(this);
                    break;
            }
        }
    }
}
