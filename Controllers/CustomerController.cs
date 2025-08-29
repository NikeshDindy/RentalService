using Microsoft.AspNetCore.Mvc;
using RentalService.Interface;
using RentalService.Models;

namespace RentalService.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerRepository _customerRepo;

        public CustomerController(ICustomerRepository customerRepo)
        {
            _customerRepo = customerRepo;
        }

        // GET: /Customer
        public async Task<IActionResult> Index()
        {
            var customers = await _customerRepo.GetAllAsync();
            return View(customers);
        }

        // GET: /Customer/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // GET: /Customer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            await _customerRepo.AddAsync(customer);
            await _customerRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: /Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            await _customerRepo.UpdateAsync(customer);
            //await _customerRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: /Customer/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // POST: /Customer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _customerRepo.DeleteAsync(id);
            await _customerRepo.SaveAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Search(string licenseNumber)
        {
            if (string.IsNullOrEmpty(licenseNumber))
                return BadRequest();

            var customer = await _customerRepo.GetByLicenseNumberAsync(licenseNumber);
            if (customer == null)
            {
                ViewBag.Message = "No customer found with this license number.";
                return View();
            }

            // Redirect to Details page if found
            return RedirectToAction("Details", new { id = customer.Id });

        }
    }
}
