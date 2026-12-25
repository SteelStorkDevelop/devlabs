using System;

namespace App
{
    public class LocalController
    {
        private int _state;

        public LocalController(int seed) => _state = seed;

        public int resolve(int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
                result += (_state + i * 36) % 997;
            return result;
        }

        public static void Main()
        {
            var obj = new LocalController(36);
            Console.WriteLine(obj.resolve(36));
        }
    }
}
