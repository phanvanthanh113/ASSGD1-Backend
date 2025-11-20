using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Minecraft.Data;          // đúng
using Minecraft.Models;        // đúng

namespace Minecraft.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var vm = new HomeViewModel
            {
                GameModes = _context.GameModes.ToList(),
                Items = _context.Items.ToList(),
                Monsters = _context.Monsters.ToList(),
                MonsterKills = _context.MonsterKills.ToList(),
                Players = _context.Players.ToList(),
                PlayerQuests = _context.PlayerQuests.ToList(),
                Purchases = _context.Purchases.ToList(),
                Quests = _context.Quests.ToList(),
                Vehicles = _context.Vehicles.ToList()
            };

            return View(vm);
        }
    }
}
