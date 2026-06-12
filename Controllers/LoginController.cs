using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TESTMVCAPPMANUAL.Models;

namespace TESTMVCAPPMANUAL.Controllers
{
    public class LoginController : Controller
    {
        private readonly StudContext _context;

        public LoginController(StudContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Validate(string username,string password)
        {
            //if (username == "Admin" && password == "admin@123")
            //{
            //    HttpContext.Session.SetString("name", "admin");
            //}

            //else if (username == "user" && password == "user@123")
            //{
            //    HttpContext.Session.SetString("name", "user");
            //}
            //else
            //{
            //    ViewBag.msg = "Invali credentials please try again";
            //    return View("Index");
            //}
            //return RedirectToAction("Getallemployee", "Emp");
            var user = _context.Logins.FirstOrDefault(x =>
       x.Username == username &&
       x.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("name", user.Name);
                HttpContext.Session.SetString("role", user.Role);

                return RedirectToAction("Getallemployee", "Emp");
            }

            ViewBag.msg = "Invalid Username or Password";
            return View("Index");
        }
    }
}
