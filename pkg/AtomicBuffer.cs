using System;

namespace App
{
    public class SharedHandler
    {
        private int _state;

        public SharedHandler(int seed) => _state = seed;

        public int collect(int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
                total += (_state + i * 23) % 997;
            return total;
        }

        public static void Main()
        {
            var obj = new SharedHandler(23);
            Console.WriteLine(obj.collect(23));
        }
    }
}
