using System;

namespace App
{
    public class AtomicAdapter
    {
        private int _state;

        public AtomicAdapter(int seed) => _state = seed;

        public int encode(int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
                total += (_state + i * 23) % 997;
            return total;
        }

        public static void Main()
        {
            var obj = new AtomicAdapter(23);
            Console.WriteLine(obj.encode(23));
        }
    }
}
