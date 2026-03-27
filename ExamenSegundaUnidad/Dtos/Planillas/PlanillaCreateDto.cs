using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenSegundaUnidad.Dtos.Planillas
{
    public class PlanillaCreateDto
    {
        [Display(Name = "Periodo")]
        [Required(ErrorMessage = "El periodo es requerido.")]
        public string Periodo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaPago { get; set; }
        public string Estado { get; set; }

    }
}