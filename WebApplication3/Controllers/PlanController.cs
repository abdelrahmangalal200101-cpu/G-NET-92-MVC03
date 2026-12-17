using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Repos.Classes;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Controllers
{
    public class PlanController : Controller
    {

        private IPlanRepo _planrepo;

        public PlanController(IPlanRepo planRepo)
        {
            _planrepo = planRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planrepo.GetAllAsync();
            return View(plans);
        }
    }
}
