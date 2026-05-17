using Microsoft.AspNetCore.Mvc;

namespace MvcBasic.Controllers
{
    public class BeginController : Controller
    {
        public IActionResult Index()
        {
            return Content("こんにちは、世界！");
        }
    }
}
