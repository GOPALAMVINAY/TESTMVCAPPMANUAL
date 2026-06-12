using Microsoft.AspNetCore.Mvc;
using TESTMVCAPPMANUAL.Models;

namespace TESTMVCAPPMANUAL.Controllers
{
    public class EmpController : Controller
    {

        private readonly StudContext _context;
        string name = "";
        string role="";
        public EmpController(StudContext context)
        {
            _context = context;
        }
        //GETTING EXITSING EMPLOYEE LIST  DETAILS
        public IActionResult Getallemployee()
        {
           name = HttpContext.Session.GetString("name");
            role = HttpContext.Session.GetString("role");
            if (name == null && role == null)
            {
                //return View("Index", "Login");
                return View("Index", "User");
            }
            ViewBag.Name = name;
            ViewBag.Role = role;
            ViewBag.employees = _context.EmpTables.ToList();
            return View();
        }

        //GETTING EMPDETAILS LIST BY ID
        public IActionResult Details(int empid)
        {
            var emp = _context.EmpTables.FirstOrDefault(f => f.Id == empid);
            return View(emp);
        }
        //ADD EMPLOYEE DETAILS SHOWING EMPTY VIEW
        public IActionResult Addemployee()
        {
            return View(new EmpTable());
        }
        //NEW  EMPLOYEE DETAILS SAVE METHOD
        [HttpPost]
        public IActionResult Addemployee([Bind("Name,Email,Password,Mobile,City")]EmpTable empTable)
        {
            var emp = _context.EmpTables.Add(empTable);
            _context.SaveChanges();
            TempData["success"] = "Data Added Sucessfully";
            return RedirectToAction(nameof(Getallemployee));
        }
        //EDIT EMPLOYEE DETAILS BASED ON ID NEED TO SHOW
        public IActionResult Editemployee(int empid)
        {
            var emp = _context.EmpTables.FirstOrDefault(f => f.Id == empid);
            return View(emp);
        }
        //EDIT EMPLOYEE DETIALS SAVING HERE
        [HttpPost]
        public IActionResult Editemployee(int id,[Bind("Id,Name,Email,Password,Mobile,City")]EmpTable empTable)
        { 
            var emp = _context.EmpTables.Update(empTable);
            _context.SaveChanges();
            TempData["Update"] = "Data Updated Sucessfully";
            return RedirectToAction(nameof(Getallemployee));
        }
        //DELETE EMPLOYEE DETAILS BASED ON ID CONFIRMATION SHOWING HERE
        public IActionResult Deleteconfirmation(int empid)
        {
            var emp = _context.EmpTables.FirstOrDefault(f => f.Id == empid);
            return View(emp);
        }
        //DELETE EMPLOYEE  DETAILS PERMANENETLY HERE
        public IActionResult Deleteemployee(int empid)
        {
            var emp = _context.EmpTables.FirstOrDefault(f => f.Id == empid);
            _context.Remove(emp);
            _context.SaveChanges();
            TempData["Delete"] = "Data Deleted Sucessfully";
            return RedirectToAction(nameof(Getallemployee));

        }
    }
}
