using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tempa.Infrastructure.Persistence;

namespace Tempa.Infrastructure.Repositories
{
    public class FarmRepository : GenericRepository<Farm>, IFarmRepository
    {
        public FarmRepository(FarmDbContext farmDbContext) : base(farmDbContext)
        {
        }
    }
}
