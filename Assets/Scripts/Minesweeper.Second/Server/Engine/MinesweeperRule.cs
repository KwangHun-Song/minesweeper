using System.Collections.Generic;
using System.Linq;
using Minesweeper.Second.Protocol;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    public class MinesweeperRule
    {
        public IReadOnlyList<GameEvent> ProcessInput(MinesweeperRecord record, MinesweeperInput input)
        {
            var events = new List<GameEvent>();

            if (!record.Cells.TryGetValue(input.position, out var cell))
                return events;

            switch (input.inputType)
            {
                case InputType.Reveal:
                    Reveal(record, cell, events);
                    break;

                case InputType.Flag:
                    SetMark(record, cell, CellState.Flagged, events);
                    break;

                case InputType.Question:
                    SetMark(record, cell, CellState.Questioned, events);
                    break;

                // 깃발/물음표 마크 해제
                case InputType.Reset:
                    SetMark(record, cell, CellState.Hidden, events);
                    break;

                case InputType.RevealAround:
                    RevealAround(record, cell, events);
                    break;
            }

            if (CanFlagRemainingMines(record))
            {
                FlagRemainingMines(record, events);
            }

            return events;
        }

        public bool IsGameEnded(MinesweeperRecord record, out GameResult result)
        {
            if (record.Cells.Values.Any(cell => cell.State == CellState.Revealed && cell.isMine))
            {
                result = GameResult.Lose;
                return true;
            }

            if (record.Cells.Values.All(IsNeutralized))
            {
                result = GameResult.Win;
                return true;
            }

            result = GameResult.None;
            return false;
        }

        // 셀이 무력화되었는가: 지뢰가 아닌 셀은 열렸고, 지뢰 셀은 깃발이 꽂힌 상태.
        private static bool IsNeutralized(Cell cell)
        {
            if (cell.State == CellState.Revealed && !cell.isMine)
                return true;

            if (cell.State == CellState.Flagged && cell.isMine)
                return true;

            return false;
        }

        // 숨겨진 셀을 연다. 주변에 지뢰가 없는 빈 셀이면 재귀적으로 주변 셀을 함께 연다.
        private void Reveal(MinesweeperRecord record, Cell cell, List<GameEvent> events)
        {
            if (cell.State != CellState.Hidden)
                return;

            cell.SetState(CellState.Revealed);
            events.Add(new CellRevealedEvent
            {
                frame = record.Frame,
                position = cell.Position,
                adjacentMineCount = cell.AdjacentMineCount,
                isMine = cell.isMine,
            });

            if (!cell.isMine && cell.AdjacentMineCount == 0)
            {
                foreach (var adjacentCell in cell.AdjacentCells)
                {
                    Reveal(record, adjacentCell, events);
                }
            }
        }

        // 열린 숫자 셀 기준, 주변 깃발 수가 숫자와 일치하면 나머지 숨겨진 주변 셀을 모두 연다. (chord)
        private void RevealAround(MinesweeperRecord record, Cell cell, List<GameEvent> events)
        {
            if (cell.State != CellState.Revealed)
                return;

            var adjacentFlagCount = cell.AdjacentCells.Count(adjacent => adjacent.State == CellState.Flagged);
            if (adjacentFlagCount != cell.AdjacentMineCount)
                return;

            foreach (var adjacentCell in cell.AdjacentCells.Where(adjacent => adjacent.State == CellState.Hidden))
            {
                Reveal(record, adjacentCell, events);
            }
        }

        // 셀의 마크 상태를 설정한다. 열린 셀이나 이미 같은 상태인 셀에는 적용되지 않는다.
        private void SetMark(MinesweeperRecord record, Cell cell, CellState mark, List<GameEvent> events)
        {
            if (cell.State == CellState.Revealed)
                return;

            if (cell.State == mark)
                return;

            ChangeState(record, cell, mark, events);
        }

        // 남은 숨겨진 셀 수가 남은 지뢰 수와 같으면, 남은 셀이 전부 지뢰이므로 자동으로 깃발을 꽂을 수 있다.
        private static bool CanFlagRemainingMines(MinesweeperRecord record)
        {
            var cells = record.Cells.Values;
            var hiddenCount = cells.Count(cell => cell.State is CellState.Hidden or CellState.Questioned);
            var mineCount = cells.Count(cell => cell.isMine);
            var revealedMineCount = cells.Count(cell => cell.State == CellState.Revealed && cell.isMine);
            var flaggedCount = cells.Count(cell => cell.State == CellState.Flagged);
            var remainingMineCount = mineCount - revealedMineCount - flaggedCount;

            return hiddenCount > 0 && hiddenCount == remainingMineCount;
        }

        private void FlagRemainingMines(MinesweeperRecord record, List<GameEvent> events)
        {
            var remainingCells = record.Cells.Values
                .Where(cell => cell.State is CellState.Hidden or CellState.Questioned);

            foreach (var cell in remainingCells)
            {
                ChangeState(record, cell, CellState.Flagged, events);
            }
        }

        private void ChangeState(MinesweeperRecord record, Cell cell, CellState state, List<GameEvent> events)
        {
            cell.SetState(state);
            events.Add(new CellStateChangedEvent
            {
                frame = record.Frame,
                position = cell.Position,
                state = state,
            });
        }
    }
}
