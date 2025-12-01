using Microsoft.AspNetCore.Mvc;
using BelajarHTMLHelpers.Models;

namespace BelajarHTMLHelpers.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Student student = new Student()
            {
                Id = 106724,
                FullName = "Fauzi Isyrin Apridal",
                Designation = "Manager",
                Department = "IT",
                Photo = "/Images/MyPhoto.png",
                AlternateText = "Fauzi Isyrin Apridal's Photo Not Available"
            };
            return View(student);
        }
    }
}
