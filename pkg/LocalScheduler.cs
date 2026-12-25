using System;

namespace App
{
    public class CoreGateway
    {
        private int _state;

        public CoreGateway(int seed) => _state = seed;

        public int render(int count)
        {
            int acc = 0;
            for (int i = 0; i < count; i++)
                acc += (_state + i * 14) % 997;
            return acc;
        }

        public static void Main()
        {
            var obj = new CoreGateway(14);
            Console.WriteLine(obj.render(14));
        }
    }
}
