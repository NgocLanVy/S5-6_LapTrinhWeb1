using Example.Models.Domain;
using Example.Models.Repository;
using Example.Models.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Example.Controllers
{
    public class StudentController : Controller
    {
        private IStudentRepository _studentRepository;

        public StudentController(IStudentRepository studentRepository)
        {
            this._studentRepository = studentRepository;
        }

        public IActionResult GetAll(string? searchString, string? type)
        {
            var allStudent = _studentRepository.GetAll(searchString, type);
            return View(allStudent);
        }

        public IActionResult GetStudentById(int id)
        {
            var student = _studentRepository.GetStudentsById(id);
            if (student == null)
                return View("NotFound");
            return View(student);
        }

        [HttpGet]
        public IActionResult AddStudent()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddStudent(VMStudent studentData)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _studentRepository.AddStudent(studentData);
                    TempData["successMessage"] = "Thêm sinh viên thành công!";
                    return RedirectToAction("GetAll");
                }
                else
                {
                    TempData["errorMessage"] = "Dữ liệu không hợp lệ!";
                    return View(studentData);
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(studentData);
            }
        }

        [HttpGet]
        public IActionResult EditStudentById(int id)
        {
            var studentVM = _studentRepository.GetStudentsById(id);
            if (studentVM == null)
                return View("NotFound");
            return View(studentVM);
        }

        [HttpPost]
        public IActionResult EditStudentById([FromRoute] int id, VMStudent student)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var studentById = _studentRepository.GetStudentsById(id);
                    if (studentById == null)
                        return View("NotFound");

                    _studentRepository.UpdateStudentById(id, student);
                    TempData["successMessage"] = "Cập nhật thành công!";
                    return RedirectToAction("GetAll");
                }
                else
                {
                    TempData["errorMessage"] = "Dữ liệu không hợp lệ!";
                    return View(student);
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = ex.Message;
                return View(student);
            }
        }

        public IActionResult DelStudentById(int id)
        {
            var student = _studentRepository.GetStudentsById(id);
            if (student == null)
                return View("NotFound");

            _studentRepository.DeleteStudentById(id);
            TempData["successMessage"] = "Xóa sinh viên thành công!";
            return RedirectToAction("GetAll");
        }
    }
}