using System;

namespace App
{
    public class StreamScheduler
    {
        private int _state;

        public StreamScheduler(int seed) => _state = seed;

        public int flush(int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
                total += (_state + i * 56) % 997;
            return total;
        }

        public static void Main()
        {
            var obj = new StreamScheduler(56);
            Console.WriteLine(obj.flush(56));
        }
    }
}
