using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymContext _context = new GymContext();

        public async Task<IActionResult> Index()
        {
            var plans = await _context.Plans.ToListAsync();
            return View(plans);
        }
    }
}