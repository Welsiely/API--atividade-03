using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
 
namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=localhost\\SQLSERVER;" + "Database=ExoApi; Trusted_Connection=True;");
            }
        }
 
        public DbSet<Projeto> Projetos { get; set; }
    }
}
 
 
