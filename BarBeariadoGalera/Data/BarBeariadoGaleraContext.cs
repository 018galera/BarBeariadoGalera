using BarBeariadoGalera.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BarBeariadoGalera.Data
{
    public class BarBeariadoGaleraContext : DbContext
    {
        public DbSet<Agendamento> Agendamentos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=(localdb)\mssqllocaldb;Database=BarBeariadoGaleraDB;Trusted_Connection=true;TrustServerCertificate=true;");
            }
        }

        public void InitializeDatabase()
        {
            this.Database.EnsureCreated();

            if (!Agendamentos.Any())
            {
                Agendamentos.Add(new Agendamento
                {
                    NomeCliente = "João Silva",
                    Servico = "Corte de Cabelo",
                    DataHora = DateTime.Now.AddDays(1)
                });
                Agendamentos.Add(new Agendamento
                {
                    NomeCliente = "Maria Santos",
                    Servico = "Barba",
                    DataHora = DateTime.Now.AddDays(2)
                });
                SaveChanges();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Agendamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NomeCliente).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Servico).IsRequired().HasMaxLength(50);
                entity.Property(e => e.DataHora).IsRequired();
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}


//Este código faz a ligação entre o sistema e o banco de dados.
//Ele cria o banco automaticamente, define a tabela de agendamentos e ainda insere alguns exemplos de dados.
//Assim, o sistema consegue salvar, buscar e excluir informações de forma automática.