using System;

namespace TrainingWorkshopSystem.Models
{
    public class WorkshopSession
    {
        public int Id { get; set; }
        public int WorkshopId { get; set; }
        public string WorkshopTitle { get; set; } = string.Empty; // populated by joins
        public DateTime SessionDate { get; set; }
        public string Location { get; set; } = string.Empty;
        public string Trainer { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int EnrolledCount { get; set; } // populated by joins
        public DateTime CreatedAt { get; set; }

        public int SeatsAvailable => Math.Max(0, Capacity - EnrolledCount);
        public bool IsFull => EnrolledCount >= Capacity;

        public void Validate()
        {
            if (WorkshopId <= 0)
                throw new ArgumentException("Please choose a workshop.");
            if (Capacity <= 0)
                throw new ArgumentException("Capacity must be at least 1.");
            if (Capacity > 1000)
                throw new ArgumentException("Capacity is unrealistically large.");
            if (SessionDate == default)
                throw new ArgumentException("Session date is required.");
        }

        public override string ToString()
            => $"{WorkshopTitle} — {SessionDate:dd MMM yyyy HH:mm} ({Location})";
    }
}
