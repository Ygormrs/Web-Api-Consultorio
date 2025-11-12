using Consultorio.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace Consultorio.Context
{
    public class ConsultorioContext : DbContext
    {
        public ConsultorioContext(DbContextOptions<ConsultorioContext> options) : base(options)
        {

        }

        public DbSet<Consulta> Consultas { get; set; }
        //public DbSet<Especialidade> Especialidades { get; set; }
        //public DbSet<Paciente> Pacientes { get; set; }
        //public DbSet<Profissional> Profissionais { get; set; }

        //Função similar ao usar Data Annotations - Fluent API
        //Estou alterando o nome da tabela e das propriedades do banco de dados.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            //var qualquer = modelBuilder.Entity<Agendamento>();

            //qualquer.ToTable("tb_agendamento"); // Alterando o nome da tabela
            //qualquer.HasKey(x => x.Id); // Alterando as propriedades
            //qualquer.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            //qualquer.Property(x => x.NomePaciente).HasColumnName("nome_paciente").HasColumnType("varchar(100)").IsRequired(); // alterando nome e o tipo
            //qualquer.Property(x => x.Horario).HasColumnName("horario").IsRequired(); // alterando nome
        }
    }
}
