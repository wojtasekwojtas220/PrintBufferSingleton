using System;

namespace PrintBufferSingleton
{
    public sealed class PrintJob
    {
        public Guid Id { get; }
        public string DocumentName { get; }
        public int Pages { get; }
        public DateTime SubmittedAt { get; }

        public PrintJob(string documentName, int pages)
        {
            if (string.IsNullOrWhiteSpace(documentName)) throw new ArgumentException("Document name required", nameof(documentName));
            if (pages < 1) throw new ArgumentOutOfRangeException(nameof(pages), "Pages must be >= 1");

            Id = Guid.NewGuid();
            DocumentName = documentName;
            Pages = pages;
            SubmittedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{SubmittedAt:yyyy-MM-dd HH:mm:ss.fff} | {Id} | {DocumentName} ({Pages}p)";
        }
    }
}
