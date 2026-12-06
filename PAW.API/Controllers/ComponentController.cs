using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ComponentController(IComponentRepository componentRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<ComponentDTO>> GetAll()
        {
            var components = await componentRepository.ReadAsync() ?? [];
            return components.Select(ComponentDTO.ConvertFrom);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ComponentDTO>> GetById(int id)
        {
            var components = await componentRepository.ReadAsync();
            var component = components.FirstOrDefault(x => x.Id == id);
            if (component == null)
                return NotFound();

            return ComponentDTO.ConvertFrom(component);
        }
    }
}
