using GarageApp.Data;
using GarageApp.EntityModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GarageApp.Controllers
{
    public class CarController : Controller
    {
        private readonly GarageAppDbContext dbContext;

        public CarController(GarageAppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            IEnumerable<Car> allCars = dbContext
                    .Cars
                    .Include(c => c.Garage)
                    .AsNoTracking()
                    .OrderBy(c => c.Make)
                    .ThenBy(c => c.Model)
                    .ThenByDescending(c => c.Year)
                    .ThenBy(c => c.CarChasisType)
                    .ToArray();

            return this.View(allCars);
        }

        [HttpGet]
        public IActionResult Details(int? id)
        {
            if (!id.HasValue || id < 0)
            {
                return BadRequest("BadRequest");
            }

            Car? car = dbContext
                .Cars
                .Include(g => g.Garage)
                .AsNoTracking()
                .SingleOrDefault(c => c.Id == id);

            if (car == null)
            {
                return this.View("NotFound");
            }

            return View(car);
        }

        [HttpGet]
        public IActionResult Search(string? make)
        {
            IQueryable<Car> carsQuery = dbContext
                .Cars
                .Include(c => c.Garage)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(make))
            {
                carsQuery = carsQuery.Where(c => c.Make.Contains(make));
            }

            IEnumerable<Car> cars = carsQuery
                .OrderBy(c => c.Make)
                .ThenBy(c => c.Model)
                .ThenByDescending(c => c.Year)
                .ThenBy(c => c.CarChasisType)
                .ToArray();

            return View("Index", cars);
        }
    }
}
