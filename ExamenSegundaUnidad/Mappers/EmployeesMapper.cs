using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenSegundaUnidad.Dtos.Empleados;
using ExamenSegundaUnidad.Entidades;

namespace ExamenSegundaUnidad.Mappers
{
    public class EmployeesMapper
    {
        public static EmpleadoEntity CreateDtoToEntity(EmpleadoCreateDto dto)
        {
            return new EmpleadoEntity
            {
                Id = Guid.NewGuid().ToString(),
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                FechaContratacion = dto.FechaContratacion,
                Activo = true
            };
        }

        public static EmpleadoEntity EditDtoToEntity(EmpleadoEntity entity, EmpleadoEditDto dto)
        {
            entity.Nombre = dto.Nombre;
            entity.Apellido = dto.Apellido;
            entity.Documento = dto.Documento;
            entity.FechaContratacion = dto.FechaContratacion;

            return entity;
        }

        public static List<PersonDto> EntityToPersonDto(List<EmpleadoEntity> entities)
        {
            return entities.Select(e => new PersonDto
            {
                Id = e.Id,
                Nombre = e.Nombre,
                Apellido = e.Apellido,
                Documento = e.Documento,
                FechaContratacion = e.FechaContratacion,
                Activo = e.Activo
            }).ToList();
        }
    }
}