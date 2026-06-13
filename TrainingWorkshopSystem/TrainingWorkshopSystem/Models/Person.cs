using System;

namespace TrainingWorkshopSystem.Models
{
    /// <summary>
    /// Base class for any person stored in the system.
    /// Demonstrates inheritance and encapsulation (private setter for Id).
    /// </summary>
    public abstract class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public string FullName => $"{FirstName} {LastName}".Trim();

        /// <summary>
        /// Each concrete person type validates its own required fields.
        /// </summary>
        public virtual void Validate()
        {
            if (string.IsNullOrWhiteSpace(FirstName))
                throw new ArgumentException("First name is required.");
            if (string.IsNullOrWhiteSpace(LastName))
                throw new ArgumentException("Last name is required.");
            if (string.IsNullOrWhiteSpace(Email))
                throw new ArgumentException("Email is required.");
            if (!Email.Contains("@") || !Email.Contains("."))
                throw new ArgumentException("Email format looks invalid.");
        }
    }
}
