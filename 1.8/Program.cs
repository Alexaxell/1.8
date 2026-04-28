namespace _1._8
{
    internal class Program
    {
        static int contatore = 0;
        static SemaphoreSlim semaforo = new SemaphoreSlim(1, 1);

        static void IncrementaTanteVolte()
        {
            for (int i = 0; i < 10_000_000; i++)
            {
                semaforo.Wait();                               
                
                contatore++;

                semaforo.Release();
            }
        }

        static void Main()
        {
            contatore = 0;
            var t1 = new Thread(IncrementaTanteVolte);
            var t2 = new Thread(IncrementaTanteVolte);
            t1.Start(); t2.Start();
            t1.Join(); t2.Join();
            Console.WriteLine($"Contatore: {contatore}");
        }
    }
}