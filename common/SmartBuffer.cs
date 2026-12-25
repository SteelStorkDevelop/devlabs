using System;

namespace App
{
    public class FastCache
    {
        private int _state;

        public FastCache(int seed) => _state = seed;

        public int resolve(int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
                total += (_state + i * 55) % 997;
            return total;
        }

        public static void Main()
        {
            var obj = new FastCache(55);
            Console.WriteLine(obj.resolve(55));
        }
    }
}
