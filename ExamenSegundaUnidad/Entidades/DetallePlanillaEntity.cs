using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ExamenSegundaUnidad.Entidades
{
    public class DetallePlanillaEntity
    {
        public string Id { get; set; }
        public int PlanillaId { get; set; }
        [ForeignKey(nameof(PlanillaId))]
        public int EmpleadoId { get; set; }
        [ForeignKey(nameof(EmpleadoId))]
        public decimal SalarioBase { get; set; }
        public decimal HorasExtras { get; set; }
        public decimal MontoHorasExtras { get; set; }
        public decimal Bonificaciones { get; set; }
        public decimal Deducciones { get; set; }
        public decimal SalarioNeto { get; set; }
        public string Comentarios { get; set; }
    }
}