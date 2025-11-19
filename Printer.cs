using System;
using System.Threading;

namespace PrintBufferSingleton
{
    public interface IPrinter
    {
        void Print(PrintJob job);
    }

    public class ConsolePrinter : IPrinter
    {
        public void Print(PrintJob job)
        {
            if (job == null) throw new ArgumentNullException(nameof(job));
            // symulujemy czas drukowania proporcjonalny do liczby stron
            Console.WriteLine($"[Printer] Rozpoczynam druk: {job}");
            Thread.Sleep(Math.Min(500 + job.Pages * 50, 2000)); // krótka symulacja
            Console.WriteLine($"[Printer] Zakończono druk: {job.DocumentName}");
        }
    }
}
