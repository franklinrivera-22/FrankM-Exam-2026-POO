using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ExamenSegundaUnidad.Dtos.Empleados
{
    public class EmpleadoCreateDto
    {
        [Display(Name = "Nombres")]
        [Required(ErrorMessage = "Los {0} son requeridos")]
        [StringLength(50, ErrorMessage = "los {0} deben tener un mínimo de {2} y máximo de {1} caracteres", MinimumLength = 3)]
        public string Nombre { get; set; }
        [Display(Name = "Apellidos")]
        [Required(ErrorMessage = "Los {0} son requeridos")]
        [StringLength(50, ErrorMessage = "los {0} deben tener un mínimo de {2} y máximo de {1} caracteres", MinimumLength = 3)]
        public string Apellido { get; set; }
        public string Documento { get; set; }
        public DateTime FechaContratacion { get; set; }
        public string Departamento { get; set; }
        public string PuestoTrabajo { get; set; }
        public decimal SalarioBase { get; set; }
        public bool Activo { get; set; }
    }
}