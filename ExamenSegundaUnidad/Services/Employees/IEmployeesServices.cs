using ExamenSegundaUnidad.Dtos.Common;
using ExamenSegundaUnidad.Dtos.Empleados;

namespace ExamenSegundaUnidad.Services.Employees
{
    public interface IEmployeesServices
    {
        Task<ResponseDto<PageDto<List<PersonDto>>>> GetPageAsync(string searchTerm = "", int page =1, int pagesize = 10);
        Task<ResponseDto<PersonDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<EmployeesActionResponseDto>> CreateAsync(EmpleadoCreateDto dto);
        Task<ResponseDto<EmployeesActionResponseDto>> EditAsync(string id, EmpleadoEditDto dto);
        Task<ResponseDto<EmployeesActionResponseDto>> DeleteAsync(string id);
        Task<ResponseDto<List<PersonDto>>> GetActiveEmployeesAsync();
    }
}