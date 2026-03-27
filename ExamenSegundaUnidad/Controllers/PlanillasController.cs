using ExamenSegundaUnidad.Dtos.Planillas;
using ExamenSegundaUnidad.Services.Planilla;
using Microsoft.AspNetCore.Mvc;

namespace ExamenSegundaUnidad.Controllers
{
    public class PlanillasController
    {
        [Route("api/planillas")]
        [ApiController]
    public class EmpleadoController : ControllerBase
    {
        private readonly IPlanillaService _personService;
        public EmpleadoController(IPlanillaService personService)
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
        public async Task<ActionResult> Create(PlanillaCreateDto dto)
        {
            var result = await _personService.CreateAsync(dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(string id, PlanillaEditDto dto)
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

         [HttpGet("Periodos")]
        public async Task<ActionResult> GetActiveEmployees()
        {
            var result = await _personService.GetActiveEmployeesAsync();
            return StatusCode(result.StatusCode, result);
        }

        //actualizar el estado de una plantilla
        [HttpPut("{id}/estado")]
        public async Task<ActionResult> UpdateEstado(string id, PlanillaEditDto dto)
        {
            await _personService.UpdateEstadoAsync(id, dto);

            return Ok();
        }

        [HttpPost("generar")]
        public async Task<ActionResult> GenerarPlanilla()
        {
            await _personService.GenerarPlanillaAsync();

            return Ok();
        }
}
}
}
    


