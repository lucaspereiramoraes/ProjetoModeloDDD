namespace ProjetoModeloDDD.Infra.Data.Context
{
    using System.Linq;
    using Microsoft.EntityFrameworkCore;
    using ProjetoModeloDDD.Domain.Entities;

    public class ProjetoModeloContext : DbContext
    {
        public ProjetoModeloContext(DbContextOptions<ProjetoModeloContext> options) : base(options)
        {
        }

        // Tabelas
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }

        // Convenções globais do modelo
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // Define tamanho padrão de 100 caracteres para strings sem MaxLength explícito
            configurationBuilder.Properties<string>().HaveMaxLength(100);
        }

        // Configurações via Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Desabilita delete em cascata por padrão
            foreach (var foreignKey in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Aplica os mapeamentos da pasta EntityConfig
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProjetoModeloContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        // Sobrescreve SaveChanges síncrono
        public override int SaveChanges()
        {
            PreencherDataCadastro();
            return base.SaveChanges();
        }

        // Sobrescreve SaveChangesAsync assíncrono
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            PreencherDataCadastro();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void PreencherDataCadastro()
        {
            foreach (var entry in ChangeTracker.Entries().Where(e => e.Metadata.FindProperty("DataCadastro") != null))
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Property("DataCadastro").CurrentValue = DateTime.Now;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Property("DataCadastro").IsModified = false;
                }
            }
        }
    }
}