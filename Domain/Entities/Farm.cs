using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public  class Farm: BaseEntity
    {
        public string Name { get; set; }
        public string Location { get; set; } 

        public virtual ICollection<Animal> Animals { get; set; }

    }
}
