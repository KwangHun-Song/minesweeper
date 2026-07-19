namespace Minesweeper.Second.Client.View
{
    public interface ICellClickListener
    {
        void OnCellClick(CellView cellView);
        void OnCellRightClick(CellView cellView);
        void OnCellMiddleClick(CellView cellView);
    }
}
