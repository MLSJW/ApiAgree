using Microsoft.EntityFrameworkCore;
using ApiAgree.Domain.Entities;

namespace ApiAgree.Data
{
    internal class ApiAgreeDbContext : DbContext
    {
        public DbSet<Contract> Contracts { get; set; }

        public ApiAgreeDbContext(DbContextOptions<ApiAgreeDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
