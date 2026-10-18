using GymManagementSystem.DbContexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly GymDbContext _dbcontext;

        public PlansController()
        {
            _dbcontext = new GymDbContext();
        }

        //Get /Plans/Index
        //Get /Plans
        public async Task<IActionResult> Index()
        {
            var plans = await _dbcontext.Plans.ToListAsync();
            return View(plans);
        }

        //Get /Plans/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _dbcontext.Plans.FindAsync(id);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}
