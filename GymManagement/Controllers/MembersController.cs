using GymManagement.BLL.Services.Interfaces;
using GymManagement.DAL.Models;
using GymManagement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.PL.Controllers
{
    public class MembersController:Controller
    {
        private readonly IMemberservice _memberfService;
        public MembersController(IMemberservice memberService) 
        {
            _memberfService = memberService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberfService.GetAllMembersAsync(ct);
            return View(members);
        }
    }
}
