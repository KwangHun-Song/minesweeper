using System.Collections.Generic;
using System.Linq;
using Minesweeper.Second.Shared;

namespace Minesweeper.Second.Server.Engine
{
    public static class MinesweeperUtility
    {
        public static Dictionary<Point, Cell> CreateCells(MinesweeperData data)
        {
            var cells = new Dictionary<Point, Cell>();
            var cellCount = data.width * data.height;
            var random = new System.Random(data.seed);

            var mineIndices = GenerateRandomIndices(data.mineCount, cellCount, random);

            // 셀들을 생성하고 지뢰 여부를 설정한다.
            for (int x = 0; x < data.width; x++)
            {
                for (int y = 0; y < data.height; y++)
                {
                    var index = y * data.width + x;
                    var isMine = mineIndices.Contains(index);
                    cells[new Point(x, y)] = new Cell(x, y, isMine);
                }
            }

            // 셀 간 인접 관계를 연결하고 주변 지뢰 수를 계산한다.
            foreach (var pair in cells)
            {
                var adjacentCells = GetAdjacentPoints(pair.Key, data.width, data.height)
                    .Select(point => cells[point])
                    .ToArray();
                pair.Value.Initialize(adjacentCells);
            }

            return cells;
        }

        // 대각선을 포함한 인접 좌표를 반환한다. 보드 범위를 벗어나는 좌표는 제외.
        public static IEnumerable<Point> GetAdjacentPoints(Point point, int width, int height)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0)
                        continue;

                    var x = point.x + dx;
                    var y = point.y + dy;
                    if (x < 0 || x >= width || y < 0 || y >= height)
                        continue;

                    yield return new Point(x, y);
                }
            }
        }

        // OrderBy(random.Next)는 열거할 때마다 재실행되므로 반드시 HashSet으로 구체화한다.
        private static HashSet<int> GenerateRandomIndices(int count, int max, System.Random random)
        {
            return Enumerable.Range(0, max)
                .OrderBy(x => random.Next())
                .Take(count)
                .ToHashSet();
        }
    }
}
