using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class AnimalFeeder: BaseEntity
    {
        public DateTime FeedTime { get; set; }
        public decimal Amount { get; set; } // kaç kg yem verildi
        public string? Notes { get; set; }
        public string Title { get; set; }

        public Guid AnimalId { get; set; }
        public virtual Animal Animal { get; set; }
        public Guid FeederId { get; set; }
        public virtual Feeder Feeder { get; set; }
    }
}
