namespace Lab_1_3
{
    class Sync
    {
        public double x = 1;
        public bool phase = true;

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Sync s = new();
            new Thread(() => {
                for (int i = 0; i < 10; i++)
                {
                    lock (s)
                    {
                        while (!s.phase)
                            Monitor.Wait(s);

                        s.x = Math.Cos(s.x);
                        Console.WriteLine($"{s.x}  ");
                        s.phase = !s.phase;
                        Monitor.Pulse(s); 
                    }
                }

            }).Start();
            new Thread(() => {
                for (int i = 0; i < 10; i++)
                {
                    lock (s)
                    {
                        while (s.phase)
                            Monitor.Wait(s);

                        s.x = Math.Acos(s.x);
                        Console.WriteLine($"{s.x}");
                        s.phase = !s.phase;
                        Monitor.Pulse(s);
                    }
                }

            }).Start();
        }
    }

}
