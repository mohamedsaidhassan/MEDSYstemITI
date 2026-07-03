using System;
using System.Collections.Generic;
using Domain.Enums;

namespace Domain.Entities
{
    public class RequestLabs : BaseEntity
    {
        public int SessionId { get; private set; }

        // REMOVED: the original single `LabTestId` FK. Per your clarification,
        // a RequestLabs represents all the lab tests requested within one
        // session, so it is a many-to-many with LabTest via the collection
        // below, not a single test.
        public DateTime RequestedAt { get; private set; }

        public LabRequestStatus Status { get; private set; }

        public virtual Session Session { get; private set; } = null!;

        public ICollection<LabTest> LabTests { get; set; } = new List<LabTest>();
    }
}
