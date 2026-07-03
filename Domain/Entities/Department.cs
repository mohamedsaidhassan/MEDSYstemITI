using System.Collections.Generic;

namespace Domain.Entities
{
    public class Department : BaseEntity
    {
        public string Name { get; set; } = null!;

        public string DepartmentMangager { get; set; } = null!; // spelling kept exactly as in the source entity

        // Head doctor of the department (1:1, optional, enforced with a unique
        // index in configuration). CHANGED to nullable: as originally written
        // this was a required (non-nullable) FK, but Doctor.DepartmentId is
        // ALSO required, which makes it impossible to ever insert the first
        // Department or the first Doctor (each needs the other to already
        // exist). Making the "head doctor" link optional breaks that deadlock;
        // a department can exist with no head yet, and one is assigned later.
        public int? DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        // All doctors that are staff members of this department (1:many, via Doctor.DepartmentId)
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
