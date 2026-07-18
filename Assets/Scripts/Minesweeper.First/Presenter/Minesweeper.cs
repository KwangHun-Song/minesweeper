using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Utility;

namespace Minesweeper.First
{
    public class Minesweeper : IMinesweeperIngame
    {
        private UniTaskCompletionSource<GameResult> _gameEnded;

        public int Width { get; }
        public int Height { get; }
        public int MineCount { get; }
        public int Seed { get; }
        public IList<IMinesweeperListener> Listeners { get; } = new List<IMinesweeperListener>();

        public Dictionary<Vector2Int, Cell> Board { get; private set; }

        public Minesweeper(int width, int height, int mineCount, int seed)
        {
            Width = width;
            Height = height;
            MineCount = mineCount;
            Seed = seed;
        }

        // board를 직접 파라미터로 받는 생성자.
        public Minesweeper(Dictionary<Vector2Int, Cell> board)
        {
            Width = board.Keys.Max(coordinate => coordinate.x);
            Height = board.Keys.Max(coordinate => coordinate.y);
            MineCount = board.Values.Count(cell => cell.Type == CellType.Mine);
            Board = board;
        }

        public bool IsGameEnded() => _gameEnded.Task.Status == UniTaskStatus.Succeeded;

        public void StartGame()
        {
            Board ??= GenerateBoard(Width, Height, MineCount, Seed);
            _gameEnded = new UniTaskCompletionSource<GameResult>();
        }

        public void EndGame(GameResult result) => _gameEnded.TrySetResult(result);
        public UniTask<GameResult> WaitUntilGameEnded() => _gameEnded.Task;

        public bool IsCleared() => Board.Values.All(IsNeutralized);
        public bool IsFailed() => Board.Values.Any(cell => cell.State == CellState.Revealed && cell.Type == CellType.Mine);

        public void InputCell(Input input)
        {
            var cell = Board[input.Coordinate];
            switch (input.InputType)
            {
                case InputType.Flag:            cell.Flag(); break;
                case InputType.Unflag:          cell.Unflag(); break;
                case InputType.Question:        cell.Question(); break;
                case InputType.Unquestion:      cell.Unquestion(); break;

                case InputType.Reveal:              Reveal(cell); break;
                case InputType.RevealAroundNumber:  RevealAroundNumber(input.Coordinate); break;

                default: throw new ArgumentException("Invalid input type");
            }

            if (CanFlagRemainingMines())
            {
                FlagRemainingMines();
            }

            if (IsCleared())
            {
                EndGame(GameResult.Win);
            }
            else if (IsFailed())
            {
                EndGame(GameResult.Lose);
            }

            Listeners.ForEach(listener => listener?.OnEndInput());
        }

        private bool IsNeutralized(Cell cell)
        {
            if (cell.State == CellState.Revealed && cell.Type != CellType.Mine)
                return true;

            if (cell.State == CellState.Flagged && cell.Type == CellType.Mine)
                return true;

            return false;
        }

        private Dictionary<Vector2Int, Cell> GenerateBoard(int width, int height, int mineCount, int seed)
        {
            var cellCount = width * height;
            var random = new System.Random(seed);

            // 랜덤한 인덱스를 생성하고, 그 중 mineCount만큼 뽑아준다. 이 인덱스에 속하면 지뢰.
            var mineIndices = Enumerable.Range(0, cellCount)
                .Shuffled(random)
                .Take(mineCount)
                .ToHashSet();

            // 먼저 모든 셀을 생성한다.
            var cells = Enumerable.Range(0, cellCount)
                .Select(i =>
                {
                    var coordinate = new Vector2Int(i % width, i / width);
                    var type = mineIndices.Contains(i) ? CellType.Mine : CellType.Empty;
                    return new Cell(coordinate, type);
                })
                .ToDictionary(cell => cell.Coordinate, cell => cell);

            // 셀들을 초기화해준다.
            cells.Values.ForEach(cell =>
            {
                cell.SetAdjacentCells(GetAdjacentCells(cells, cell.Coordinate, width, height).ToArray());
                cell.SetMineCount(CalculateMineCount(cells, cell.Coordinate, width, height));
            });

            return cells;
        }

        private void Reveal(Cell cell)
        {
            if (cell.State != CellState.Hidden)
                return;

            cell.Reveal();

            // 지뢰가 없는 셀이면 주변 셀을 모두 표시한다. 재귀적으로 실행된다.
            if (cell.MineCount == 0)
            {
                cell.AdjacentCells.ForEach(Reveal);
            }
        }

        // 주변 셀 중 숨겨져 있는 셀을 모두 표시한다.
        private void RevealAroundNumber(Vector2Int coordinate)
        {
            var cell = Board[coordinate];
            if (cell.State != CellState.Revealed)
                return;

            var adjacentCells = cell.AdjacentCells;
            var adjacentFlagCount = adjacentCells.Count(adjacentCell => adjacentCell.State == CellState.Flagged);

            if (adjacentFlagCount != cell.MineCount)
                return;

            adjacentCells
                .Where(adjacentCell => adjacentCell.State == CellState.Hidden)
                .ForEach(Reveal);
        }

        private bool CanFlagRemainingMines()
        {
            var hiddenCount = Board.Values.Count(cell => cell.State is CellState.Hidden or CellState.Questioned);
            var revealedMineCount = Board.Values.Count(cell => cell.State == CellState.Revealed && cell.Type == CellType.Mine);
            var flaggedCount = Board.Values.Count(cell => cell.State == CellState.Flagged);
            var remainingMineCount = MineCount - revealedMineCount - flaggedCount;

            return hiddenCount == remainingMineCount;
        }

        private void FlagRemainingMines()
        {
            Board.Values
                .Where(cell => cell.State is CellState.Hidden or CellState.Questioned)
                .ForEach(cell => cell.Flag());
        }

        private static IEnumerable<Cell> GetAdjacentCells(Dictionary<Vector2Int, Cell> cells, Vector2Int coordinate, int width, int height)
        {
            foreach (var adjacentCoordinate in coordinate.GetAdjacentCoordinates(width, height))
            {
                yield return cells[adjacentCoordinate];
            }
        }

        private static int CalculateMineCount(Dictionary<Vector2Int, Cell> cells, Vector2Int coordinate, int width, int height)
        {
            var cell = cells[coordinate];
            return cell.AdjacentCells.Count(adjacentCell => adjacentCell.Type == CellType.Mine);
        }
    }
}
