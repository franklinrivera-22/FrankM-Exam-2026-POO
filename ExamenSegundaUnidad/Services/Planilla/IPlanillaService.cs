using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExamenSegundaUnidad.Dtos.Common;
using ExamenSegundaUnidad.Dtos.Empleados;
using ExamenSegundaUnidad.Dtos.Planillas;

namespace ExamenSegundaUnidad.Services.Planilla
{
    public interface IPlanillaService
    {
        Task<ResponseDto<PageDto<List<PlanillaDto>>>> GetPageAsync(string searchTerm = "", int page =1, int pagesize = 10);
        Task<ResponseDto<PlanillaDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<EmployeesActionResponseDto>> CreateAsync(PlanillaCreateDto dto);
        Task<ResponseDto<EmployeesActionResponseDto>> EditAsync(string id, PlanillaEditDto dto);
        Task<ResponseDto<EmployeesActionResponseDto>> DeleteAsync(string id);
        Task<ResponseDto<List<PersonDto>>> GetActiveEmployeesAsync();
        Task<ResponseDto<EmployeesActionResponseDto>> UpdateEstadoAsync(string id, PlanillaEstadoUpdateDto dto);
        Task UpdateEstadoAsync(string id, PlanillaEditDto dto);
        Task GenerarPlanillaAsync();
    }

    public class PlanillaEstadoUpdateDto
    {
    }
}