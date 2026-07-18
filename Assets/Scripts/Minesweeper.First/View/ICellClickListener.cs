namespace Minesweeper.First
{
    public interface ICellClickListener
    {
        void OnCellClick(CellView cellView);
        void OnCellRightClick(CellView cellView);
        void OnCellMiddleClick(CellView cellView);
    }
}
