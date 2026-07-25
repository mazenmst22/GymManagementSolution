using GymManagement.DAL.Repositories.Classes;
using GymManagement.DAL.Repositories.Interfaces;
using GymManagement.DbContexts;
using GymManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        //private readonly GymDbContext _context = new GymDbContext();
        private readonly IGenericRepository<Plan> _planRepository;
        public PlansController(IGenericRepository<Plan> planRepository)  //Asking CLR  to  inject object
        {
            _planRepository = planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct=default)
        {
            //var plans = await _context.Plans.ToListAsync();
            var plans = await _planRepository.GetAllAsync(ct: ct);
            return View(plans);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            //var plan = await _context.Plans.FirstOrDefaultAsync(p => p.Id == id);
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan == null) return RedirectToAction(nameof(Index));
            return View(plan);
        }
    }
}
