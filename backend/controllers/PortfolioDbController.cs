using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using backend.types.db;
using Microsoft.EntityFrameworkCore;

namespace backend.controllers
{
    public class PortfolioDbController(DbContextOptions<PortfolioDbController> options)
        : DbContext(options)
    {
        public DbSet<ArtsType> Arts { get; init; }
    }
}
