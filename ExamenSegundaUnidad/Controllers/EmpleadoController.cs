using ExamenSegundaUnidad.Dtos.Empleados;
using ExamenSegundaUnidad.Services.Employees;
using Microsoft.AspNetCore.Mvc;

namespace ExamenSegundaUnidad.Controllers
{
    [Route("api/empleados")]
    [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IEmployeesServices _personService;
        public EmpleadoController(IEmployeesServices personService)
        {
           _personService = personService;
        }

        [HttpGet]
        public async Task<ActionResult> GetPage(string searchTerm = "", int page = 1, int pagesize = 10)
        {
            var response = await _personService.GetPageAsync(searchTerm, page, pagesize);

            return StatusCode(response.StatusCode, response);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult> GetOne(string dni)
        {
            Console.WriteLine(dni);
            var result = await _personService.GetOneByIdAsync(dni);
            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<ActionResult> Create(EmpleadoCreateDto dto)
        {
            var result = await _personService.CreateAsync(dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, EmpleadoEditDto dto)
        {
            var result = await _personService.EditAsync(id, dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(string id)
        {
            var result = await _personService.DeleteAsync(id);

            return StatusCode(result.StatusCode, result);
        }

         [HttpGet("activos")]
        public async Task<ActionResult> GetActiveEmployees()
        {
            var result = await _personService.GetActiveEmployeesAsync();
            return StatusCode(result.StatusCode, result);
        }
    }
}