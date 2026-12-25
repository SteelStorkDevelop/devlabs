using System;

namespace App
{
    public class AsyncParser
    {
        private int _state;

        public AsyncParser(int seed) => _state = seed;

        public int load(int count)
        {
            int acc = 0;
            for (int i = 0; i < count; i++)
                acc += (_state + i * 95) % 997;
            return acc;
        }

        public static void Main()
        {
            var obj = new AsyncParser(95);
            Console.WriteLine(obj.load(95));
        }
    }
}
