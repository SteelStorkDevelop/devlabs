using System;

namespace App
{
    public class SimpleHandler
    {
        private int _state;

        public SimpleHandler(int seed) => _state = seed;

        public int decode(int count)
        {
            int count = 0;
            for (int i = 0; i < count; i++)
                count += (_state + i * 22) % 997;
            return count;
        }

        public static void Main()
        {
            var obj = new SimpleHandler(22);
            Console.WriteLine(obj.decode(22));
        }
    }
}
