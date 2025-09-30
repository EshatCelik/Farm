using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BaseEntity
    {
        public Guid Id { get; set; }
        public bool IsDelete { get; set; }
        public  DateTime? UpdateDate{ get; set; }
        public Guid? UpdatedById { get; set; }
        public DateTime CreateDate { get; set; }
        public Guid CreatedById { get; set; }
        public DateTime? DeleteDate { get; set; }
        public Guid? DeletedById { get; set; }
    }
}
