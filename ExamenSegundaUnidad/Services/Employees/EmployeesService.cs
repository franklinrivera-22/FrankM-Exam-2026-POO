using ExamenSegundaUnidad.Constants;
using ExamenSegundaUnidad.Database;
using ExamenSegundaUnidad.Dtos.Common;
using ExamenSegundaUnidad.Dtos.Empleados;
using ExamenSegundaUnidad.Entidades;
using ExamenSegundaUnidad.Mappers;
using Microsoft.EntityFrameworkCore;

namespace ExamenSegundaUnidad.Services.Employees
{
    public class EmployeesService : IEmployeesServices
    {
        private readonly EmployeesDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;
        public EmployeesService(EmployeesDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }

        public async Task<ResponseDto<PageDto<List<PersonDto>>>> GetPageAsync(string searchTerm = "", int page =1, int pagesize = 10)
        {
            pagesize = Math.Abs(pagesize);
            page = Math.Abs(page);
        
            pagesize = pagesize <= 0 ? PAGE_SIZE : pagesize;
            pagesize = pagesize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pagesize;

            int startIndex = (page - 1) * pagesize;

            IQueryable<EmpleadoEntity> employeesQuery = _context.Empleados;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                employeesQuery = employeesQuery.Where( x => (x.Id + " " + x.Nombre + " " + x.Apellido).Contains(searchTerm));
                
            }
            int totalRows = await employeesQuery.CountAsync();
            var employeesEntity = await employeesQuery.OrderBy(x => x.Nombre)
            .Skip(startIndex)
            .Take(pagesize)
            .ToListAsync();

            return new ResponseDto<PageDto<List<PersonDto>>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Status = true,
                Data = new PageDto<List<PersonDto>>
                {
                    CurrentPage = page == 0 ? 1 : page,
                    PageSize = pagesize,
                    TotalItems = totalRows,
                    TotalPages = (int)Math.Ceiling(((double)totalRows / pagesize)),
                    Items = EmployeesMapper.EntityToPersonDto(employeesEntity),
                    HasNextPage = startIndex + pagesize < PAGE_SIZE_LIMIT && page < (int)Math.Ceiling(((double)totalRows / pagesize)),
                    HasPreviousPage = page > 1

                }
            };
        }

        public async Task<ResponseDto<PersonDto>> GetOneByIdAsync(string id)
        {
            var employeesEntity = await _context.Empleados
            .FirstOrDefaultAsync(p => p.Id == id);

            if (employeesEntity is null)
            {
                return new ResponseDto<PersonDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }
            return new ResponseDto<PersonDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = new PersonDto
                {
                    Id = employeesEntity.Id,
                    Nombre = employeesEntity.Nombre,
                    Apellido = employeesEntity.Apellido,
                    Documento = employeesEntity.Documento,
                    FechaContratacion = employeesEntity.FechaContratacion,
                    Activo = employeesEntity.Activo
                }
            };

        }


        public async Task<ResponseDto<EmployeesActionResponseDto>> CreateAsync(EmpleadoCreateDto dto)
        {
            EmpleadoEntity employeesEntity = EmployeesMapper.CreateDtoToEntity(dto);

            _context.Empleados.Add(employeesEntity);

            await _context.SaveChangesAsync();
   
            return new ResponseDto<EmployeesActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new EmployeesActionResponseDto
                {
                    Id = employeesEntity.Id
                }
            };
        }
    
        public async Task<ResponseDto<EmployeesActionResponseDto>> EditAsync(string id, EmpleadoEditDto dto)
        {
            var employeesEntity = await _context.Empleados
                .FirstOrDefaultAsync(p => p.Id == id);

            if (employeesEntity is null)
            {
                return new ResponseDto<EmployeesActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }
            
            var employeesEntityEdited = EmployeesMapper.EditDtoToEntity(employeesEntity, dto);

            _context.Empleados.Update(employeesEntityEdited);

            await _context.SaveChangesAsync();


            return new ResponseDto<EmployeesActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = new EmployeesActionResponseDto
                {
                    Id = employeesEntityEdited.Id
                }
            };
        }

        public async Task<ResponseDto<EmployeesActionResponseDto>> DeleteAsync(string id)
        {
            var employeesEntity = await _context.Empleados.FirstOrDefaultAsync(p => p.Id == id);

            if (employeesEntity is null)
            {
                return new ResponseDto<EmployeesActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

    
            employeesEntity.Activo = false;
            _context.Empleados.Update(employeesEntity);

            await _context.SaveChangesAsync();

            return new ResponseDto<EmployeesActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Data = new EmployeesActionResponseDto
                {
                    Id = employeesEntity.Id,

                }
            };
        }

        Task<ResponseDto<PageDto<List<PersonDto>>>> IEmployeesServices.GetPageAsync(string searchTerm, int page, int pagesize)
        {
            throw new NotImplementedException();
        }

        Task<ResponseDto<PersonDto>> IEmployeesServices.GetOneByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        Task<ResponseDto<EmployeesActionResponseDto>> IEmployeesServices.DeleteAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto<List<PersonDto>>> GetActiveEmployeesAsync()
        {
            throw new NotImplementedException();
        }
    }
}