namespace Domain.Entities
{
    public class LabTest : BaseEntity
    {
        public string TestName { get; private set; } = null!;

        public string Description { get; private set; } = null!;
        public ICollection<LabTestElement> LabTestElements { get; } = new List<LabTestElement>();

    }
}
