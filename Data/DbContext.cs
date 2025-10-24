using ktraweb3.Models;
using ktraweb3.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ktraweb3.Data
{
    public class HvtContext : DbContext
    {
        public HvtContext(DbContextOptions<HvtContext> options) : base(options) { }

        public DbSet<HvtComputer> HvtComputers { get; set; }
    }
}
