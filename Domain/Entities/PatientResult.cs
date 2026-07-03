using System.Collections.Generic;

namespace Domain.Entities
{
    public class PatientResult : BaseEntity
    {
        // FKs from Patient, Session and LabTest
        public int PatientId { get; set; }

        public int SessionId { get; set; }

        public int LabTestId { get; set; }

        public string AIClassifiedReport { get; set; } = string.Empty;

        public string AISuggestion { get; set; } = string.Empty;

        public string Summary { get; set; } = string.Empty;

        // Navigation Properties
        public Patient Patient { get; set; } = null!;

        public Session Session { get; set; } = null!;

        public LabTest labTest { get; set; } = null!; // naming kept exactly as in the source entity

        public ICollection<PatientResultElement> ResultElements { get; set; } = new List<PatientResultElement>();
    }
}
