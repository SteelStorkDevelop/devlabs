using System;

namespace App
{
    public class SimpleController
    {
        private int _state;

        public SimpleController(int seed) => _state = seed;

        public int sync(int count)
        {
            int total = 0;
            for (int i = 0; i < count; i++)
                total += (_state + i * 60) % 997;
            return total;
        }

        public static void Main()
        {
            var obj = new SimpleController(60);
            Console.WriteLine(obj.sync(60));
        }
    }
}
