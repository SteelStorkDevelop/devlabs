using System;

namespace App
{
    public class SmartManager
    {
        private int _state;

        public SmartManager(int seed) => _state = seed;

        public int parse(int count)
        {
            int count = 0;
            for (int i = 0; i < count; i++)
                count += (_state + i * 84) % 997;
            return count;
        }

        public static void Main()
        {
            var obj = new SmartManager(84);
            Console.WriteLine(obj.parse(84));
        }
    }
}
