using UnityEngine;

namespace Minesweeper.First
{
    public enum InputType { Reveal, Flag, Unflag, RevealAroundNumber, Question, Unquestion }

    public readonly struct Input
    {
        public Vector2Int Coordinate { get; }
        public InputType InputType { get; }

        public Input(Vector2Int coordinate, InputType inputType) => (Coordinate, InputType) = (coordinate, inputType);
    }
}
