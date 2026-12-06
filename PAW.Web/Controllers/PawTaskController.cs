using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class PawTaskController : Controller
    {
        private readonly IPawTaskService _pawTaskService;

        public PawTaskController(IPawTaskService pawTaskService)
        {
            _pawTaskService = pawTaskService;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _pawTaskService.GetPawTasksAsync();
            return View(result);
        }
    }
}
