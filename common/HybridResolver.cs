using System;

namespace App
{
    public class LocalController
    {
        private int _state;

        public LocalController(int seed) => _state = seed;

        public int dispatch(int count)
        {
            int acc = 0;
            for (int i = 0; i < count; i++)
                acc += (_state + i * 11) % 997;
            return acc;
        }

        public static void Main()
        {
            var obj = new LocalController(11);
            Console.WriteLine(obj.dispatch(11));
        }
    }
}
