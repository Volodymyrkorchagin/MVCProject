using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFinalMVCProject.Models;
using MyFinalMVCProject.MyData;
using MyFinalMVCProject.MyFilters;

namespace MyFinalMVCProject.Controllers
{
    [ServiceFilter(typeof(MyValidFilter))]
    public class SupplierController : Controller
    {
        private  MyContext _context;
        public SupplierController(MyContext context) => _context = context;

        public IActionResult Index()
        {
            var suppliers = _context.Suppliers
                .Include(s => s.Stationeries)
                .ToList();

            return View(suppliers);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AddSupplier()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult AddSupplier(Supplier newSupplier)
        {
            if (ModelState.IsValid)
            {
                _context.Suppliers.Add(newSupplier);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(newSupplier);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSupplier(int id)
        {
            var supplier = _context.Suppliers.Find(id);
            if (supplier == null)
                return NotFound();

            return View(supplier);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateSupplier(Supplier supplier,int id)
        {
            if (ModelState.IsValid)
            {
                var s = _context.Suppliers.Find(id);
                if (s != null)
                {
                    s.Name = supplier.Name;
                    s.City = supplier.City;
                    s.Email = supplier.Email;

                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }

            return View(supplier);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteSupplier(int id)
        {
            var s = _context.Suppliers.Find(id);
            if (s == null)
                return NotFound();

            _context.Suppliers.Remove(s);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}