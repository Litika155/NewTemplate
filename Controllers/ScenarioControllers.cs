using Microsoft.AspNetCore.Mvc;
using NewTemplate.Models;
using NewTemplate.Service.Interfaces;
namespace NewTemplate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScenarioController : ControllerBase
    {
        private readonly IScenarioService _service;

        public ScenarioController(IScenarioService service)
        {
            _service = service;
        }

        [HttpGet("{id}")]
        public IActionResult GetScenario(int id) => Ok(_service.GetScenarioById(id));

        [HttpGet]
        public IActionResult GetAllScenarios() => Ok(_service.GetAllScenarios());

        [HttpPost]
        public IActionResult CreateScenario([FromBody] Scenario scenario)
        {
            _service.CreateScenario(scenario);
            return Ok("Scenario created successfully.");
        }

        [HttpPut("{id}")]
        public IActionResult UpdateScenario(int id, [FromBody] Scenario scenario)
        {
            if (id != scenario.ScenarioId)
            {
                return BadRequest("Scenario ID mismatch.");
            }

            _service.UpdateScenario(scenario);
            return Ok("Scenario updated successfully.");
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteScenario(int id)
        {
            _service.DeleteScenario(id);
            return Ok("Scenario deleted successfully.");
        }
    }
}