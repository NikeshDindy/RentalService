using Microsoft.AspNetCore.Mvc;
using RentalService.Interface;
using RentalService.Models;

namespace RentalService.Controllers
{
    public class CarController : Controller // FIX: Inherit from Controller to access View()
    {
        private readonly ICarRepository _carRepo;

        public CarController(ICarRepository carRepository)
        {
            _carRepo = carRepository;
        }

        // GET: /Car
        public async Task<IActionResult> Index()
        {
            var cars = await _carRepo.GetAllAsync();
            return View(cars);
        }

        // GET: /Car/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var car = await _carRepo.GetByIdAsync(id);
            if (car == null) return NotFound();
            return View(car);
        }

        // GET: /Car/Create
        public IActionResult Create() => View();

        // POST: /Car/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Car car)
        {
            if (ModelState.IsValid)
            {
                await _carRepo.AddAsync(car);
                await _carRepo.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(car);
        }

        // GET: /Car/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _carRepo.GetByIdAsync(id);
            if (car == null) return NotFound();
            return View(car);
        }

        // POST: /Car/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Car car)
        {
            if (ModelState.IsValid)
            {
                await _carRepo.UpdateAsync(car);
                //await _carRepo.SaveAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(car);
        }

        // GET: /Car/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _carRepo.GetByIdAsync(id);
            if (car == null) return NotFound();
            return View(car);
        }

        // POST: /Car/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _carRepo.DeleteAsync(id);
            await _carRepo.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
