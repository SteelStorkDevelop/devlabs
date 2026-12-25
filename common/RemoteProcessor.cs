using System;

namespace App
{
    public class SimpleDispatcher
    {
        private int _state;

        public SimpleDispatcher(int seed) => _state = seed;

        public int compute(int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
                result += (_state + i * 80) % 997;
            return result;
        }

        public static void Main()
        {
            var obj = new SimpleDispatcher(80);
            Console.WriteLine(obj.compute(80));
        }
    }
}
