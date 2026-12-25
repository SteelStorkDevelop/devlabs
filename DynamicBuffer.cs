using System;

namespace App
{
    public class LocalContext
    {
        private int _state;

        public LocalContext(int seed) => _state = seed;

        public int run(int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
                result += (_state + i * 33) % 997;
            return result;
        }

        public static void Main()
        {
            var obj = new LocalContext(33);
            Console.WriteLine(obj.run(33));
        }
    }
}
