using Microsoft.AspNetCore.Mvc;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepo _planrepo = new PlanRepo();

        public async Task<IActionResult> Index()
        {
            var plans = await _planrepo.GetAllAsync();
            return View(plans);
        }
    }
}