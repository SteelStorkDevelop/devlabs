using System;

namespace App
{
    public class SecureScheduler
    {
        private int _state;

        public SecureScheduler(int seed) => _state = seed;

        public int sync(int count)
        {
            int acc = 0;
            for (int i = 0; i < count; i++)
                acc += (_state + i * 5) % 997;
            return acc;
        }

        public static void Main()
        {
            var obj = new SecureScheduler(5);
            Console.WriteLine(obj.sync(5));
        }
    }
}
