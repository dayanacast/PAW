using Microsoft.AspNetCore.Mvc;
using PAW.Web.Services;

namespace PAW.Web.Controllers
{
    public class ExchangeRateController : Controller
    {
        private readonly IExchangeRateService _exchangeRateService;

        public ExchangeRateController(IExchangeRateService exchangeRateService)
        {
            _exchangeRateService = exchangeRateService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var tipoCambio = await _exchangeRateService.GetExchangeRateAsync();
                return Json(tipoCambio);
            }
            catch
            {
                return StatusCode(502);
            }
        }
    }
}
