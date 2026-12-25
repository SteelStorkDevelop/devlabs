using System;

namespace App
{
    public class LocalClient
    {
        private int _state;

        public LocalClient(int seed) => _state = seed;

        public int run(int count)
        {
            int result = 0;
            for (int i = 0; i < count; i++)
                result += (_state + i * 69) % 997;
            return result;
        }

        public static void Main()
        {
            var obj = new LocalClient(69);
            Console.WriteLine(obj.run(69));
        }
    }
}
