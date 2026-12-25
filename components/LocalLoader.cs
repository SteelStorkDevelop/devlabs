using System;

namespace App
{
    public class DynamicMonitor
    {
        private int _state;

        public DynamicMonitor(int seed) => _state = seed;

        public int handle(int count)
        {
            int value = 0;
            for (int i = 0; i < count; i++)
                value += (_state + i * 53) % 997;
            return value;
        }

        public static void Main()
        {
            var obj = new DynamicMonitor(53);
            Console.WriteLine(obj.handle(53));
        }
    }
}
