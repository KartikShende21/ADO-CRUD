using ADO.BussenessLayer.Interface;
using ADO.Models.Models;
using Microsoft.AspNetCore.Mvc;

namespace ADO.PresentationLayer.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public IActionResult Create()
        {
            var viewModel = new StudentViewModel
            {
                studentDTO = new StudentDTO(),
                StudentsList = _studentService.list(),
            };
            return View(viewModel);
        }
        [HttpPost]
        public IActionResult Create(StudentViewModel viewModel)
        {

            if (viewModel.studentDTO != null)
            {
                _studentService.Create(viewModel.studentDTO);
                return RedirectToAction("Create");
            }

            viewModel.StudentsList = _studentService.list();
            return View(viewModel);
        }

        public IActionResult Delete(int Id)
        {
            _studentService.Delete(Id);
            return RedirectToAction("Create");
        }
        public IActionResult Edit(int Id)
        {
            var student = _studentService.GetById(Id);

            var viewModel = new StudentViewModel
            {
                studentDTO = student,
                StudentsList = _studentService.list()
            };

            ViewBag.IsUpdate = true;
            return View("Create", viewModel);
        }
        [HttpPost]
        public IActionResult Update(StudentDTO studentDTO)
        {
            _studentService.Update(studentDTO);
            return RedirectToAction("Create");
        }


    }
}
