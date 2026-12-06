using Microsoft.AspNetCore.Mvc;
using PAW.DataAccess.Repositories;
using PAW.Models.DTO;

namespace PAW.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserActionController(IUserActionRepository userActionRepository) : ControllerBase
    {
        [HttpGet]
        public async Task<IEnumerable<UserActionDTO>> GetAll()
        {
            var userActions = await userActionRepository.ReadAsync() ?? [];
            return userActions.Select(UserActionDTO.ConvertFrom);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserActionDTO>> GetById(int id)
        {
            var userActions = await userActionRepository.ReadAsync();
            var userAction = userActions.FirstOrDefault(x => x.Id == id);
            if (userAction == null)
                return NotFound();

            return UserActionDTO.ConvertFrom(userAction);
        }
    }
}
