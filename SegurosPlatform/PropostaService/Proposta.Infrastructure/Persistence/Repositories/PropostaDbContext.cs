using Microsoft.EntityFrameworkCore;

namespace Proposta.Infrastructure.Persistence.Repositories
{
    public class PropostaDbContext : DbContext
    {
        public PropostaDbContext(DbContextOptions<PropostaDbContext> options)
            : base(options) { }

        public DbSet<Domain.Entities.Proposta> Propostas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Domain.Entities.Proposta>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Cliente)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(p => p.Valor)
                      .HasPrecision(18, 4); // Define precisão e escala para evitar truncamento
            });
        }
    }
}