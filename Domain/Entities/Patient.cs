using System;

namespace Domain.Entities
{
    public class Patient : BaseEntity
    {
        // NOTE: these three properties are fully private (private getter AND
        // setter). As written there is no public way for application code to
        // set or read them, and no constructor is provided either - only EF
        // Core (via reflection) can materialize them from the database. See
        // README for the recommended fix. Kept as-is here since you did not
        // ask to change entity access modifiers, only to add configuration.
        private string FirstName { get; set; } = string.Empty;
        private string LastName { get; set; } = string.Empty;
        private int Age { get; set; }

        public DateTime DateOfBirth { get; set; }

        public ICollection<Session> Sessions { get; set; }
    }
}
