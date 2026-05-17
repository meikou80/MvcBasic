using Microsoft.AspNetCore.Mvc;
using MvcBasic.Models;

namespace MvcBasic.Controllers
{
    public class BeginController : Controller
    {
        private readonly MvcBasicContext _context;

        public BeginController(MvcBasicContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return Content("こんにちは、世界！");
        }

        public IActionResult List()
        {
            return View(_context.Members.ToList());
        }
    }
}
