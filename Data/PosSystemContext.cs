using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PosSystem.Models;

namespace PosSystem.Data
{
    public class PosSystemContext : DbContext
    {
        public PosSystemContext (DbContextOptions<PosSystemContext> options)
            : base(options)
        {
        }

        public DbSet<PosSystem.Models.UserTypeTable> UserTypeTable { get; set; } = default!;
    }
}
