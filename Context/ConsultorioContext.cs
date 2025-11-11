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
        public DbSet<Agendamento> agendamentos { get; set; }
    }
}
