using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class UserActionController : Controller
    {
        private readonly IUserActionService _userActionService;

        public UserActionController(IUserActionService userActionService)
        {
            _userActionService = userActionService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _userActionService.GetUserActionsAsync();
            return View(result);
        }
    }
}
