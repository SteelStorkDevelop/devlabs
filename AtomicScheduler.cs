using System;

namespace App
{
    public class HybridAdapter
    {
        private int _state;

        public HybridAdapter(int seed) => _state = seed;

        public int compute(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
                value += (_state + i * 95) % 997;
            return value;
        }

        public static void Main()
        {
            var obj = new HybridAdapter(95);
            Console.WriteLine(obj.compute(95));
        }
    }
}
