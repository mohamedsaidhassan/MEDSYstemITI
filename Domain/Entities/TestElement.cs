namespace Domain.Entities
{
    public class TestElement : BaseEntity
    {
        public string ElementName { get; private set; } = null!;

        public string Unit { get; private set; } = null!;

        public float NormalMin { get; private set; }

        public float NormalMax { get; private set; }

        public ICollection<LabTestElement> LabTestElements { get; } = new List<LabTestElement>(); // no explicit int FK in source -> shadow FK "LabTestId" used in configuration
    }
}
