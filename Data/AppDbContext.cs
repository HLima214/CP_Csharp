using CP1_CSharp.Model;
using Microsoft.EntityFrameworkCore;

namespace CP1_CSharp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RM551528_Fornecedor> RM551528_Fornecedor { get; set; }
        public DbSet<RM551528_Pedido> RM551528_Pedido { get; set; }
        public DbSet<RM551528_Produto> RM551528_Produto { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RM551528_Fornecedor>().ToTable("RM551528_Fornecedor");
            modelBuilder.Entity<RM551528_Produto>().ToTable("RM551528_Produto");
            modelBuilder.Entity<RM551528_Pedido>().ToTable("RM551528_Pedido");
        }

    }
}
