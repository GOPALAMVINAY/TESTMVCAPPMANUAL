using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TESTMVCAPPMANUAL.Models;

namespace TESTMVCAPPMANUAL.Controllers
{
    public class UserController : Controller
    {
        private readonly StudContext _context;

        public UserController(StudContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Validate(string username, string password)
        {
            var user = _context.Logins.FirstOrDefault(x=>x.Username == username && x.Password == password);
            if (user == null)
            {
                ViewBag.msg = "Invalid credentials please try again";
                return View("Index");
            }
            else if (user != null)
            {
                HttpContext.Session.SetString("name", user.Name);
                HttpContext.Session.SetString("role", user.Role);
            }
            return RedirectToAction("Getallemployee", "Emp");

        }

    }
}
