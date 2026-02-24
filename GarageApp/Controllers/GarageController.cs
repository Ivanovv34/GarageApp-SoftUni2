using GarageApp.Data;
using GarageApp.EntityModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarageApp.Controllers
{
    public class GarageController : Controller
    {
        private readonly GarageAppDbContext dbContext;

        public GarageController(GarageAppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Garage> allGarages = dbContext
                .Garages
                .Include(g => g.Cars)
                .AsNoTracking()
                .ToArray();

            return this.View(allGarages);
        }

        [HttpGet]
        public IActionResult Details(string? id)
        {
            if(string.IsNullOrWhiteSpace(id))
            {
                return this.View("BadRequest");
            }

            bool isGuidValid = Guid.TryParse(id, out Guid guid);

            if (!isGuidValid)
            {
                return this.View("BadRequest");
            }

            Garage? garage = dbContext
                    .Garages
                    .Include(g => g.Cars)
                    .SingleOrDefault(g => g.Id == guid);

            if(garage == null)
            {
                return this.View("NotFound");
            }

            return this.View(garage);
        }
    }
}
