using System;

namespace Minesweeper.Second.Client
{
    public static class Constants
    {
        public const int EasyWidth = 9;
        public const int EasyHeight = 9;
        public const int EasyMineCount = 10;

        public const int MediumWidth = 16;
        public const int MediumHeight = 16;
        public const int MediumMineCount = 40;

        public const int HardWidth = 30;
        public const int HardHeight = 16;
        public const int HardMineCount = 99;

        public static (int width, int height, int mineCount) GetBoardSetting(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Easy => (EasyWidth, EasyHeight, EasyMineCount),
            Difficulty.Medium => (MediumWidth, MediumHeight, MediumMineCount),
            Difficulty.Hard => (HardWidth, HardHeight, HardMineCount),
            _ => throw new ArgumentException($"Invalid difficulty: {difficulty}"),
        };
    }
}
