using System;

namespace TrainingWorkshopSystem.Models
{
    public class Enrolment
    {
        public int Id { get; set; }
        public int LearnerId { get; set; }
        public int SessionId { get; set; }
        public DateTime EnrolledAt { get; set; }
        public string Status { get; set; } = "Confirmed";

        // Display-only fields populated via joins
        public string LearnerName { get; set; } = string.Empty;
        public string LearnerEmail { get; set; } = string.Empty;
        public string WorkshopTitle { get; set; } = string.Empty;
        public DateTime SessionDate { get; set; }

        public void Validate()
        {
            if (LearnerId <= 0)
                throw new ArgumentException("Please choose a learner.");
            if (SessionId <= 0)
                throw new ArgumentException("Please choose a session.");
        }
    }
}
