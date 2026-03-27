using Microsoft.EntityFrameworkCore;
using ExamenSegundaUnidad.Database;
using ExamenSegundaUnidad.Dtos.Common;
using ExamenSegundaUnidad.Dtos.Planillas;
using ExamenSegundaUnidad.Entidades;
using ExamenSegundaUnidad.Constants;
using ExamenSegundaUnidad.Mappers;
using ExamenSegundaUnidad.Services.Planilla;

namespace ExamenSegundaUnidad.Services.Planilla
{
    public class PlanillaService : IPlanillaServices
    {
        private readonly EmployeesDbContext _context;
        private readonly int PAGE_SIZE;
        private readonly int PAGE_SIZE_LIMIT;
        public PlanillaService(EmployeesDbContext context, IConfiguration configuration)
        {
            _context = context;
            PAGE_SIZE = configuration.GetValue<int>("PageSize");
            PAGE_SIZE_LIMIT = configuration.GetValue<int>("PageSizeLimit");
        }

        public async Task<ResponseDto<PageDto<List<PlanillaDto>>>> GetPageAsync(string searchTerm = "", int page =1, int pagesize = 10)
        {
            pagesize = Math.Abs(pagesize);
            page = Math.Abs(page);
        
            pagesize = pagesize <= 0 ? PAGE_SIZE : pagesize;
            pagesize = pagesize > PAGE_SIZE_LIMIT ? PAGE_SIZE_LIMIT : pagesize;

            int startIndex = (page - 1) * pagesize;

            IQueryable<PlanillaEntity> planillasQuery = _context.Planillas;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                planillasQuery = planillasQuery.Where( x => (x.Id + " " + x.Periodo).Contains(searchTerm));
                
            }
            int totalRows = await planillasQuery.CountAsync();
            var planillasEntity = await planillasQuery.OrderBy(x => x.Periodo)
            .Skip(startIndex)
            .Take(pagesize)
            .ToListAsync();

            return new ResponseDto<PageDto<List<PlanillaDto>>>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTERS_FOUND,
                Status = true,
                Data = new PageDto<List<PlanillaDto>>
                {
                    CurrentPage = page == 0 ? 1 : page,
                    PageSize = pagesize,
                    TotalItems = totalRows,
                    TotalPages = (int)Math.Ceiling(((double)totalRows / pagesize)),
                    Items = PlanillaMappers.PlanillaEntityToDto(planillasEntity),
                    HasNextPage = startIndex + pagesize < PAGE_SIZE_LIMIT && page < (int)Math.Ceiling(((double)totalRows / pagesize)),
                    HasPreviousPage = page > 1

                }
            };
        }

        public async Task<ResponseDto<PlanillaDto>> GetOneByIdAsync(string id)
        {
            var planillasEntity = await _context.Planillas
            .FirstOrDefaultAsync(p => p.Id == id);

            if (planillasEntity is null)
            {
                return new ResponseDto<PlanillaDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }
            return new ResponseDto<PlanillaDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planillasEntity.Id,
                    Periodo = planillasEntity.Periodo,
                    FechaCreacion = planillasEntity.FechaCreacion,
                    FechaPago = planillasEntity.FechaPago,
                    Estado = planillasEntity.Estado
                }
            };

        }


        public async Task<ResponseDto<PlanillaActionResponseDto>> CreateAsync(PlanillaCreateDto dto)
        {
            PlanillaEntity planillasEntity = PlanillaMappers.CreateDtoToEntity(dto);

            _context.Planillas.Add(planillasEntity);

            await _context.SaveChangesAsync();
   
            return new ResponseDto<PlanillaActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new PlanillaActionResponseDto
                {
                    Id = planillasEntity.Id
                }
            };
        }
    
        public async Task<ResponseDto<PlanillaActionResponseDto>> EditAsync(string id, PlanillaEditDto dto)
        {
            var planillasEntity = await _context.Planillas
                .FirstOrDefaultAsync(p => p.Id == id);

            if (planillasEntity is null)
            {
                return new ResponseDto<PlanillaActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }
            
            var planillasEntityEdited = PlanillaMappers.PlanillaEditDtoToDto(planillasEntity, dto);

            _context.Planillas.Update(planillasEntityEdited);

            await _context.SaveChangesAsync();


            return new ResponseDto<PlanillaActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Data = new PlanillaActionResponseDto
                {
                    Id = planillasEntityEdited.Id
                }
            };
        }

        public async Task<ResponseDto<PlanillaActionResponseDto>> DeleteAsync(string id)
        {
            var planillasEntity = await _context.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (planillasEntity is null)
            {
                return new ResponseDto<PlanillaActionResponseDto>
                {
                    StatusCode = HttpStatusCode.NOT_FOUND,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }


            _context.Planillas.Update(planillasEntity);

            await _context.SaveChangesAsync();

            return new ResponseDto<PlanillaActionResponseDto>
            {
                StatusCode = HttpStatusCode.OK,
                Status = true,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Data = new PlanillaActionResponseDto
                {
                    Id = planillasEntity.Id,
                }
            };
        }

        Task<ResponseDto<PageDto<List<PlanillaDto>>>> IPlanillaServices.GetPageAsync(string searchTerm, int page, int pagesize)
        {
            throw new NotImplementedException();
        }

        Task<ResponseDto<PlanillaDto>> IPlanillaServices.GetOneByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        Task<ResponseDto<PlanillaActionResponseDto>> IPlanillaServices.DeleteAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseDto<List<PlanillaDto>>> GetActivePlanillasAsync()
        {
            throw new NotImplementedException();
        }
    }

    public interface IPlanillaServices
    {
        Task<ResponseDto<PlanillaActionResponseDto>> DeleteAsync(string id);
        Task<ResponseDto<PlanillaDto>> GetOneByIdAsync(string id);
        Task<ResponseDto<PageDto<List<PlanillaDto>>>> GetPageAsync(string searchTerm, int page, int pagesize);
    }
}