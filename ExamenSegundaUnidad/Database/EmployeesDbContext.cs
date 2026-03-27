using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ExamenSegundaUnidad.Database
{
    public class EmployeesDbContext : DbContext
    {
        public EmployeesDbContext(DbContextOptions<EmployeesDbContext> options) : base(options)
        {
        }

        public DbSet<Entidades.EmpleadoEntity> Empleados { get; set; }
        public DbSet<Entidades.PlanillaEntity> Planillas { get; set; }
        public DbSet<Entidades.DetallePlanillaEntity> DetallesPlanilla { get; set; }
    }
}