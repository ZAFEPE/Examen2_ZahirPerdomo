using Examen.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Examen.API.DataBase
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<InventoryEntity> Herramientas { get; set; }
    }
}