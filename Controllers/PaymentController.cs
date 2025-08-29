using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RentalService.Interface;
using RentalService.Models;

namespace RentalService.Controllers
{
    public class PaymentController:Controller
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IRentalRepository _rentalRepo;

        public PaymentController(IPaymentRepository paymentRepo, IRentalRepository rentalRepo)
        {
            _paymentRepo = paymentRepo;
            _rentalRepo = rentalRepo;
        }

        // GET: /Payment
        public async Task<IActionResult> Index()
        {
            var payments = await _paymentRepo.GetAllAsync();
            return View(payments);
        }

        // GET: /Payment/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var payment = await _paymentRepo.GetByIdAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        // GET: /Payment/Create
        //public async Task<IActionResult> Create()
        //{
        //    // Show rentals in dropdown
        //    var rentals = await _rentalRepo.GetAllAsync();
        //    ViewBag.RentalId = new SelectList(rentals, "Id", "Id"); // can display Id or custom info

        //    return View();
        //}


        public async Task<IActionResult> Create()
        {
            // Include Car and Customer for display
            var rentals = await _rentalRepo.GetAllWithDetailsAsync();

            ViewBag.RentalId = new SelectList(
                rentals.Select(r => new { r.Id, Display = $"{r.Car.Model} - {r.Customer.Name}" }),
                "Id",
                "Display"
            );

            return View();
        }



        // POST: /Payment/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(Payment payment)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.RentalId = new SelectList(await _rentalRepo.GetAllAsync(), "Id", "Id", payment.RentalId);
        //        return View(payment);
        //    }

        //    payment.PaymentDate = DateTime.Now; // auto-set payment date
        //    await _paymentRepo.AddAsync(payment);
        //    await _paymentRepo.SaveAsync();

        //    return RedirectToAction(nameof(Index));
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Payment payment)
        {
            if (!ModelState.IsValid)
            {

                //var errors = ModelState.Values.SelectMany(v => v.Errors)
                //                 .Select(e => e.ErrorMessage)
                //                 .ToList();
                //return Content("Validation failed: " + string.Join("; ", errors));

                var rentals = await _rentalRepo.GetAllWithDetailsAsync();

                ViewBag.RentalId = new SelectList(
                    rentals.Select(r => new { r.Id, Display = $"{r.Car.Model} - {r.Customer.Name}" }),
                    "Id",
                    "Display",
                    payment.RentalId
                );
                return View(payment);
            }

            payment.PaymentDate = DateTime.Now;
            await _paymentRepo.AddAsync(payment);
            await _paymentRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }




        // GET: /Payment/Edit/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var payment = await _paymentRepo.GetByIdAsync(id);
        //    if (payment == null) return NotFound();

        //    ViewBag.RentalId = new SelectList(await _rentalRepo.GetAllAsync(), "Id", "Id", payment.RentalId);
        //    return View(payment);
        // }


        public async Task<IActionResult> Edit(int id)
        {
            var payment = await _paymentRepo.GetByIdAsync(id);
            if (payment == null) return NotFound();

            var rentals = await _rentalRepo.GetAllWithDetailsAsync();

            ViewBag.RentalId = new SelectList(
                rentals.Select(r => new { r.Id, Display = $"{r.Customer.Name} - {r.Car.Model}" }),
                "Id",
                "Display",
                payment.RentalId
            );

            return View(payment);
        }

        // POST: /Payment/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(Payment payment)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        ViewBag.RentalId = new SelectList(await _rentalRepo.GetAllAsync(), "Id", "Id", payment.RentalId);
        //        return View(payment);
        //    }

        //    await _paymentRepo.UpdateAsync(payment);
        //    await _paymentRepo.SaveAsync();

        //    return RedirectToAction(nameof(Index));
        //}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Payment payment)
        {
            if (!ModelState.IsValid)
            {
                var rentals = await _rentalRepo.GetAllWithDetailsAsync();
                ViewBag.RentalId = new SelectList(
                    rentals.Select(r => new { r.Id, Display = $"{r.Customer.Name} - {r.Car.Model}" }),
                    "Id",
                    "Display",
                    payment.RentalId
                );
                return View(payment);
            }

            await _paymentRepo.UpdateAsync(payment);
            await _paymentRepo.SaveAsync();

            return RedirectToAction(nameof(Index));
        }


        // GET: /Payment/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
           var payment =  await _paymentRepo.GetWithRentalDetailsAsync(id);
            if (payment == null) return NotFound();
            return View(payment);
        }

        // POST: /Payment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
          
            await _paymentRepo.DeleteAsync(id);
            await _paymentRepo.SaveAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
