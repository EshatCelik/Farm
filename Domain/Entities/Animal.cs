namespace Domain.Entities
{
    public class Animal: BaseEntity
    {
        public string Name { get; set; }
        public string Type { get; set; } // enum yapılabilir cinsi seçilebilir sonra yapılacak
        public int Age { get; set; }
        public decimal Weight { get; set; }
        public DateTime BirthDate { get; set; }
        public Guid FarmId { get; set; }
        public Farm Farm { get; set; }

        public virtual ICollection<AnimalFeeder> AnimalFeeder { get; set; }
    }
}
