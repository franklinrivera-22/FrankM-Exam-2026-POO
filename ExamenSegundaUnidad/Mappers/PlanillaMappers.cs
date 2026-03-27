using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenSegundaUnidad.Dtos.Planillas;
using ExamenSegundaUnidad.Entidades;

namespace ExamenSegundaUnidad.Mappers
{
    public class PlanillaMappers
    {
        public static PlanillaEntity PlanillaCreateDtoToEntity(PlanillaCreateDto planillaCreateDto)
        {
            return new PlanillaEntity
            {
                Id = Guid.NewGuid().ToString(),
                Periodo = planillaCreateDto.Periodo,
                FechaCreacion = DateTime.Now,
                FechaPago = planillaCreateDto.FechaPago,
                Estado = planillaCreateDto.Estado
            };
        }

        public static PlanillaDto PlanillaEditDtoToDto(PlanillaEditDto planillaEditDto, string id)
        {
            return new PlanillaDto
            {
                Id = id,
                Periodo = planillaEditDto.Periodo,
                FechaCreacion = DateTime.Now,
                FechaPago = planillaEditDto.FechaPago,
                Estado = planillaEditDto.Estado
            };
        }

        public static List<PlanillaDto> PlanillaEntityToDto(List<PlanillaEntity> planillaEntities)
        {
            return planillaEntities.Select(x => new PlanillaDto
            {
                Id = x.Id,
                Periodo = x.Periodo,
                FechaCreacion = x.FechaCreacion,
                FechaPago = x.FechaPago,
                Estado = x.Estado
            }).ToList();
        }

        internal static PlanillaEntity CreateDtoToEntity(PlanillaCreateDto dto)
        {
            throw new NotImplementedException();
        }

        internal static PlanillaEntity PlanillaEditDtoToDto(PlanillaEntity planillasEntity, PlanillaEditDto dto)
        {
            throw new NotImplementedException();
        }
    }
}