using System;

namespace App
{
    public class RemoteProcessor
    {
        private int _state;

        public RemoteProcessor(int seed) => _state = seed;

        public int sync(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
                value += (_state + i * 76) % 997;
            return value;
        }

        public static void Main()
        {
            var obj = new RemoteProcessor(76);
            Console.WriteLine(obj.sync(76));
        }
    }
}
