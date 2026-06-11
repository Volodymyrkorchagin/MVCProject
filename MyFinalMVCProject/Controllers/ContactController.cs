using Microsoft.AspNetCore.Mvc;
using MyFinalMVCProject.Models;
using MyFinalMVCProject.MyData;

namespace MyFinalMVCProject.Controllers
{
    public class ContactController : Controller
    {
        private MyContext _context;

        public ContactController(MyContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(UsersContact message)
        {
            if (!ModelState.IsValid)
            {
                return View(message);
            }

            _context.UsersContact.Add(message);
            _context.SaveChanges();
            TempData["Success"] = "Message sent!";

            return RedirectToAction("Contact");
        }
    }
}