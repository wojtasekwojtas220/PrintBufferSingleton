using System;
using System.Threading.Tasks;

namespace PrintBufferSingleton
{
    class Program
    {
        static void Main()
        {
            var buffer = PrintBuffer.Instance;
            buffer.Clear(); // czysty start testów

            var printer = new ConsolePrinter();

            // dodajemy kilka zadań
            buffer.Enqueue(new PrintJob("DokumentA.pdf", 3));
            buffer.Enqueue(new PrintJob("Raport_B.docx", 10));
            buffer.Enqueue(new PrintJob("Propozycja.pptx", 7));

            Console.WriteLine("Początkowa lista zadań w buforze:");
            foreach (var job in buffer.GetAll())
                Console.WriteLine(job);

            // drukujemy jedno zadanie
            Console.WriteLine("\nWykonuję PrintNext()...");
            buffer.PrintNext(printer);

            Console.WriteLine($"\nZadania pozostałe w buforze (Count={buffer.Count}):");
            foreach (var job in buffer.GetAll())
                Console.WriteLine(job);

            // TEST: równoległe dodawanie zadań (wątkowość)
            Console.WriteLine("\nUruchamiam równoległe dodawanie zadań (200 wpisów)...");
            Parallel.For(0, 200, i =>
            {
                var job = new PrintJob($"Auto_{i}.pdf", (i % 10) + 1);
                PrintBuffer.Instance.Enqueue(job);
            });

            Console.WriteLine($"Liczba zadań po równoległym enqueue: {PrintBuffer.Instance.Count}");

            // symulujemy drukowanie kilku następnych zadań
            Console.WriteLine("\nDrukuję 5 następnych zadań...");
            for (int i = 0; i < 5; i++)
            {
                buffer.PrintNext(printer);
            }

            Console.WriteLine($"\nProcessedCount: {buffer.ProcessedCount}, Remaining: {buffer.Count}");

            Console.WriteLine("\nNaciśnij dowolny klawisz aby zakończyć...");
            Console.ReadKey();
        }
    }
}
