namespace Domain.Entities
{
    public   class Feeder: BaseEntity // Yemlik
    {
        public string Name { get; set; }
        public string? Location { get; set; }
        public decimal Capaticy { get; set; }
        public decimal CurrentAmount { get; set; }
        public Guid FarmId { get; set; }
        public virtual Farm Farm { get; set; }

        public virtual ICollection<AnimalFeeder> AnimalFeeder { get; set; } = new List<AnimalFeeder>();
    }
}
