using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace ExamenSegundaUnidad.Entidades
{
    public class PlanillaEntity
    {
        [Key]
        [Column("id")]
        public string Id { get; set; }
        [Column("periodo")]
        [Required]
        public string Periodo { get; set; }
        [Column("fecha_creacion")]
        public DateTime FechaCreacion { get; set; }
        [Column("fecha_pago")]
        public DateTime FechaPago { get; set; }
        [Column("estado")]
        public string Estado { get; set; }
    }
}