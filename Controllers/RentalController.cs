using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentalService.Enums;
using RentalService.Interface;
using RentalService.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace RentalService.Controllers
{
    public class RentalController:Controller
    {
        private readonly IRentalRepository _rentalRepo;
        private readonly ICarRepository _carRepo;
        private readonly ICustomerRepository _customerRepo;

        public RentalController(IRentalRepository rentalRepo, ICarRepository carRepo, ICustomerRepository customerRepo)
        {
            _rentalRepo = rentalRepo;
            _carRepo = carRepo;
            _customerRepo = customerRepo;
        }

        public async Task<IActionResult> Index()
        {
            var rentals = await _rentalRepo.GetAllWithDetailsAsync();
            return View(rentals);
        }

        // GET: /Rental/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental == null) return NotFound();
            return View(rental);
        }

        public async Task<IActionResult> Create()
        {
            // use only available cars for the dropdown
            var availableCars = await _carRepo.GetAvailableCarsAsync();
            var getAllCustomers = await _customerRepo.GetAllAsync();

            ViewBag.AvailableCars = new SelectList(availableCars,"Id","Model");
            ViewBag.AllCustomers =  new SelectList(getAllCustomers,"Id", "Name");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Rental rental)
        {
            if (!ModelState.IsValid)
            {
                var availableCars = await _carRepo.GetAvailableCarsAsync();
                var getAllCustomers = await _customerRepo.GetAllAsync();
                ViewBag.AvailableCars = new SelectList(availableCars, "Id", "Model", rental.CarId);
                ViewBag.AllCustomers = new SelectList(getAllCustomers, "Id", "Name", rental.CustomerId);
                return View(rental);
                //var errors = ModelState.Values.SelectMany(v => v.Errors)
                //                 .Select(e => e.ErrorMessage)
                //                 .ToList();
                //return Content("Validation failed: " + string.Join("; ", errors));
            }

            var car = await _carRepo.GetByIdAsync(rental.CarId);
            if (car == null || !car.IsAvailable)
            {
                ModelState.AddModelError("CarId", "Selected car is not available.");
                ViewBag.AvailableCars = new SelectList(await _carRepo.GetAvailableCarsAsync(), "Id", "Model", rental.CarId);
                ViewBag.AllCustomers = new SelectList(await _customerRepo.GetAllAsync(), "Id", "Name", rental.CustomerId);
                return View(rental); // <-- return view instead of BadRequest
            }


            // Calculate total cost (Days * DailyRate)
            //var car = await _carRepo.GetByIdAsync(rental.CarId);
            //if (car == null || !car.IsAvailable) return BadRequest("Car not available");

            var days = (rental.EndDate - rental.StartDate).Days;
            rental.TotalCost = days * car.DailyRate;
            
            rental.Status = RentalStatus.Booked;
            //rental.Status = "Booked";

            // add the new rental to db
            await _rentalRepo.AddAsync(rental);
            await _rentalRepo.SaveAsync();

            // make the car as unavailable
            car.IsAvailable = false;
            await _carRepo.UpdateAsync(car);
            await _carRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Rental/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental == null) return NotFound();

            ViewBag.CarId = new SelectList(await _carRepo.GetAllAsync(), "Id", "Model", rental.CarId);
            ViewBag.CustomerId = new SelectList(await _customerRepo.GetAllAsync(), "Id", "Name", rental.CustomerId);

            return View(rental);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Rental rental)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CarId = new SelectList(await _carRepo.GetAllAsync(), "Id", "Model", rental.CarId);
                ViewBag.CustomerId = new SelectList(await _customerRepo.GetAllAsync(), "Id", "Name", rental.CustomerId);

                return View(rental);
            }

            await _rentalRepo.UpdateAsync(rental);
            await _rentalRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Rental/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental == null) return NotFound();
            return View(rental);
        }

        // POST: /Rental/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rental = await _rentalRepo.GetByIdAsync(id);
            if (rental != null)
            {
                // If rental deleted, mark car available again
                var car = await _carRepo.GetByIdAsync(rental.CarId);
                if (car != null)
                {
                    car.IsAvailable = true;
                    await _carRepo.UpdateAsync(car);
                    await _carRepo.SaveAsync();
                }
            }

            await _rentalRepo.DeleteAsync(id);
            await _rentalRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
