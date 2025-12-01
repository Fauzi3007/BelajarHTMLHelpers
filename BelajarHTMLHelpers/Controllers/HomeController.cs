using BelajarHTMLHelpers.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Diagnostics;

namespace BelajarHTMLHelpers.Controllers
{
    public class HomeController : Controller
    {


        //public IActionResult Index()
        //{
        //    Employee emp = new Employee()
        //    {
        //        Id = 1,
        //        Name = "Fauzi Isyrin Apridal",
        //        Gender = "Male",
        //        DateOfBirth = DateTime.Parse("2003-07-21"),
        //        Salary = 5059000,
        //        DepartmentId = 1,
        //        Address = "Karawaci, Tangerang, Banten, 15551, Indonesia"
        //    };

        //    List<Department> ListDepartments = new List<Department>()
        //    {
        //        new Department() {Id = 1, Name="IT" },
        //        new Department() {Id = 2, Name="HR" },
        //        new Department() {Id = 3, Name="Payroll" },
        //    };
        //    ViewBag.Departments = ListDepartments;



        //    return View(emp);
        //}

        [HttpGet]
        public IActionResult Index()
        {
            // Populating Employee with some dummy data
            var model = new Employee
            {
                Name = "Pranaya Rout",
                Age = 35,
                Salary = 55000.00m,
                IsEmployed = true,
                DateOfBirth = new DateTime(1988, 02, 29),
                Gender = Gender.Male,
                Skills = new List<string>() { "C#", "ASP.NET Core" },
                ProfilePicture = null,
                UserId = Guid.NewGuid(),
                WorkingHours = new TimeSpan(8, 0, 0) // 8 hours
            };
            return View(model);
        }
        [HttpPost]
        public IActionResult Index(Employee model)
        {
            if (ModelState.IsValid)
            {
                // Save the model to the database or process it here.
                return RedirectToAction("Success");
            }
            return View(model);
        }
        public string Success()
        {
            return "Employee Created/Modified Successfully";
        }

        public IActionResult Company()
        {
            Company company = new Company();

            return View(company);
        }

        [HttpPost]
        public string Company(Company company)
        {
            if (company.SelectedDepartment <=0)
            {
                return "You did not select any department";
            }
            else
            {
                return "You selected department id: " + company.SelectedDepartment;
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
