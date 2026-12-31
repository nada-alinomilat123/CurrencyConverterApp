using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverterApp
{
    public static class Favorites
    {
        private static readonly List<(string From, string To)> pairs =
            new List<(string From, string To)>();

        public static IReadOnlyList<(string From, string To)> All => pairs;

        // يرجع false إذا كان الزوج موجوداً
        public static bool Add(string from, string to)
        {
            var pair = (from, to);
            if (pairs.Contains(pair)) return false;
            pairs.Add(pair);
            return true;
        }

        public static void Remove(string from, string to)
        {
            pairs.Remove((from, to));
        }

        public static void Clear()
        {
            pairs.Clear();
        }
    }
}