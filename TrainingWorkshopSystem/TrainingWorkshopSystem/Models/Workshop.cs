using System;

namespace TrainingWorkshopSystem.Models
{
    public class Workshop
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(Title))
                throw new ArgumentException("Workshop title is required.");
            if (Title.Length > 120)
                throw new ArgumentException("Title is too long (max 120 chars).");
        }

        public override string ToString() => Title;
    }
}
