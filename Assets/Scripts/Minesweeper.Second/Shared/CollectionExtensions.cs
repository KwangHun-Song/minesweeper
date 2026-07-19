using System;
using System.Collections.Generic;
using System.Linq;

namespace Minesweeper.Second.Shared
{
    public static class CollectionExtensions
    {
        public static IEnumerable<T> Shuffled<T>(this IEnumerable<T> list, System.Random random)
        {
            return list.OrderBy(item => random.Next());
        }

        public static void ForEach<T>(this IEnumerable<T> list, Action<T> action)
        {
            foreach (var item in list)
            {
                action?.Invoke(item);
            }
        }
    }
}
