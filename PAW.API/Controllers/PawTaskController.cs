using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PawTaskController(IPawTaskRepository pawTaskRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<PawTaskDTO>> GetAll()
        {
            var pawTasks = await pawTaskRepository.ReadAsync() ?? [];
            return pawTasks.Select(PawTaskDTO.ConvertFrom);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PawTaskDTO>> GetById(int id)
        {
            var pawTask = await pawTaskRepository.FindAsync(id);
            if (pawTask == null)
                return NotFound();

            return PawTaskDTO.ConvertFrom(pawTask);
        }
    }
}
