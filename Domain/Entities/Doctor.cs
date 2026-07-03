using Domain.Enums;
using Domain.Entities.Baseperson;

namespace Domain.Entities
{
    public class Doctor : BasePerson
    {
        public string Name { get; private set; } = null!;

        public string Specialization { get; private set; } = null!;

        public string Contact { get; private set; } = null!;

        public Gender Gender { get; set; }

        public int DepartmentId { get; private set; }   // FK -> Department (required staff membership)

        public Department Department { get; private set; } = null!;
    }
}
