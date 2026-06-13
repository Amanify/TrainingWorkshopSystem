using System;

namespace TrainingWorkshopSystem.Models
{
    /// <summary>
    /// A Learner is a Person enrolled in workshops.
    /// </summary>
    public class Learner : Person
    {
        public DateTime? DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; }

        public override void Validate()
        {
            base.Validate();
            if (DateOfBirth.HasValue && DateOfBirth.Value > DateTime.Today)
                throw new ArgumentException("Date of birth cannot be in the future.");
        }
    }
}
