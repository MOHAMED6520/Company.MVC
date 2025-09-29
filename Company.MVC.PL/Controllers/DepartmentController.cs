using AutoMapper;
using Company.MVC.BLL;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace Company.MVC.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;
        private readonly IMapper _mapper;

        public DepartmentController(IDepartmentRepository departmentRepository , IMapper mapper)
        {
            _departmentRepository = departmentRepository;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult Index()
        {
            var departments = _departmentRepository.GetAll();
            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(DepartmentActionDto model)
        {
            if (ModelState.IsValid)
            {
                var department= _mapper.Map<Department>(model);
                //var department = new Department()
                //{
                //    Code = model.Code,
                //    Name = model.Name,
                //    CreateAt = model.CreateAt
                //};
                var Count = _departmentRepository.Add(department);
                if (Count > 0)
                {
                    TempData["Massege"] = $"New Department has created";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Details(int?id , string ViewName = "Details")
        {
            if (id is null) return BadRequest("Invalid Id");
            var department = _departmentRepository.Get(id.Value);
            if (department == null) return NotFound(new { StatusCode = 400, Message = $"Department with id {id} Not Found" });
            var model = _mapper.Map<DepartmentActionDto>(department);
            return View(ViewName, model );
        }
        [HttpGet]
        public IActionResult Edit(int? id )
        {
            return Details(id, "Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute]int id , DepartmentActionDto model)
        {
            if (ModelState.IsValid)
            {
                var department = _mapper.Map<Department>(model);
              
                department.Id = id;

                var Count = _departmentRepository.Update(department);
                if (Count > 0)
                {
                    TempData["Massege"] = $"Employee With Name {model.Name} Is Updated";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            return Details(id, "Delete");
        }
        [HttpPost]
        public IActionResult Delete([FromRoute] int id, DepartmentActionDto model)
        {
            var department = _mapper.Map<Department>(model);
            department.Id = id;
            var Count = _departmentRepository.Delete(department);
                    return RedirectToAction(nameof(Index));
        }
    }
}
