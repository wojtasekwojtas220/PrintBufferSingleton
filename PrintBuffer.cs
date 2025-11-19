using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;

namespace PrintBufferSingleton
{
    /// <summary>
    /// Thread-safe Singleton PrintBuffer that manages print jobs in a FIFO queue.
    /// </summary>
    public sealed class PrintBuffer
    {
        private static PrintBuffer? _instance;
        private static readonly object _instanceLock = new object();

        // synchronizes access to the queue and counters
        private readonly object _queueLock = new object();
        private readonly Queue<PrintJob> _queue = new Queue<PrintJob>();

        private int _processedCount = 0;

        // prywatny konstruktor
        private PrintBuffer() { }

        // publiczny dostęp do instancji (Singleton)
        public static PrintBuffer Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_instanceLock)
                    {
                        if (_instance == null)
                        {
                            _instance = new PrintBuffer();
                        }
                    }
                }
                return _instance;
            }
        }

        // liczba zadań aktualnie w buforze
        public int Count
        {
            get
            {
                lock (_queueLock) { return _queue.Count; }
            }
        }

        // liczba przetworzonych zadań (statystyka)
        public int ProcessedCount
        {
            get
            {
                lock (_queueLock) { return _processedCount; }
            }
        }

        public void Enqueue(PrintJob job)
        {
            if (job == null) throw new ArgumentNullException(nameof(job));
            lock (_queueLock)
            {
                _queue.Enqueue(job);
            }
        }

        public PrintJob? Dequeue()
        {
            lock (_queueLock)
            {
                if (_queue.Count == 0) return null;
                _processedCount++;
                return _queue.Dequeue();
            }
        }

        public PrintJob? Peek()
        {
            lock (_queueLock)
            {
                return _queue.Count == 0 ? null : _queue.Peek();
            }
        }

        public void PrintNext(IPrinter printer)
        {
            if (printer == null) throw new ArgumentNullException(nameof(printer));
            var job = Dequeue();
            if (job != null)
            {
                // symulacja druku
                printer.Print(job);
            }
        }

        public IReadOnlyCollection<PrintJob> GetAll()
        {
            lock (_queueLock)
            {
                return new ReadOnlyCollection<PrintJob>(new List<PrintJob>(_queue));
            }
        }

        public void Clear()
        {
            lock (_queueLock)
            {
                _queue.Clear();
                _processedCount = 0;
            }
        }
    }
}
