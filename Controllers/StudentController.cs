using Microsoft.AspNetCore.Mvc;
using Oct_core_CURD.Models;

namespace Oct_core_CURD.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentDBContext _db;
        public StudentController(StudentDBContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddStudent()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddStudent(Student std)
        {
            _db.tblStudents.Add(std);
            int n= _db.SaveChanges();
            if (n>0)
            {
                ViewBag.msg = "Record inserted Successfully...";
            }
            else
            {
                ViewBag.msg = "Record Not inserted!!!!!!";
            }

                return View();
        }
    }
}
