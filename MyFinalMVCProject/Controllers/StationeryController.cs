using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyFinalMVCProject.Models;
using MyFinalMVCProject.MyData;
using MyFinalMVCProject.MyFilters;

namespace MyFinalMVCProject.Controllers
{
    [ServiceFilter(typeof(MyValidFilter))]
    public class StationeryController : Controller
    {
        private MyContext _context;
        public StationeryController(MyContext context) => _context = context;

        public IActionResult Index()
        {
            var stationery = _context.Stationeries
                .Include(s => s.Supplier)
                .ToList();

            return View(stationery);
        }

        public IActionResult AddStationery()
        {
            ViewBag.Suppliers = _context.Suppliers
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                }).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult AddStationery(Stationery newStationery)
        {
            _context.Stationeries.Add(newStationery);
            _context.SaveChanges();

            return View(newStationery);
        }

        public IActionResult UpdateStationery(int id)
        {
            var stationery = _context.Stationeries.Find(id);
            if (stationery == null)
                return NotFound();

            ViewBag.Suppliers = _context.Suppliers
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                }).ToList();

            return View(stationery);
        }

        [HttpPost]
        public IActionResult UpdateStationery(Stationery stationery, int id)
        {
            if (ModelState.IsValid)
            {
                var s = _context.Stationeries.Find(id);
                if (s != null)
                {
                    s.Title = stationery.Title;
                    s.Brand = stationery.Brand;
                    s.Price = stationery.Price;
                    s.SupplierId = stationery.SupplierId;

                    _context.SaveChanges();
                }
                return RedirectToAction("Index");
            }

            ViewBag.Suppliers = _context.Suppliers
                .Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Name
                }).ToList();

            return View(stationery);
        }

        [HttpPost]
        public IActionResult DeleteStationery(int id)
        {
            var s = _context.Stationeries.Find(id);
            if (s == null)
                return NotFound();

            _context.Stationeries.Remove(s);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}