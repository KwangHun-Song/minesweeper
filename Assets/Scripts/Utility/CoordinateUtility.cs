using System.Collections.Generic;
using UnityEngine;

namespace Utility
{
    public static class CoordinateUtility
    {
        // 좌표의 인접한 좌표를 반환한다. 대각선 포함.
        public static IEnumerable<Vector2Int> GetAdjacentCoordinates(this Vector2Int coordinate, int width, int height)
        {
            foreach (var delta in GetAdjacentNormalizedCoordinates())
            {
                var targetCoordinate = new Vector2Int(coordinate.x + delta.x, coordinate.y + delta.y);
                if (IsValidCoordinate(targetCoordinate, width, height))
                    yield return targetCoordinate;
            }
        }

        private static (int x, int y)[] GetAdjacentNormalizedCoordinates()
        {
            return new (int x, int y)[]
            {
                (-1, -1),
                (0, -1),
                (1, -1),
                (-1, 0),
                (1, 0),
                (-1, 1),
                (0, 1),
                (1, 1),
            };
        }

        private static bool IsValidCoordinate(Vector2Int coordinate, int width, int height)
        {
            if (coordinate.x < 0 || coordinate.x >= width)
                return false;

            if (coordinate.y < 0 || coordinate.y >= height)
                return false;

            return true;
        }
    }
}
