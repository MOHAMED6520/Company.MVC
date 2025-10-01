using AutoMapper;
using Company.MVC.BLL;
using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.Threading.Tasks;

namespace Company.MVC.PL.Controllers
{
    public class DepartmentController : Controller
    {
        //private readonly IDepartmentRepository _departmentRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DepartmentController(/*IDepartmentRepository departmentRepository*/ IUnitOfWork unitOfWork , IMapper mapper)
        {
            //_departmentRepository = departmentRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var departments = await _unitOfWork.departmentRepository.GetAllAsync();
            return View(departments);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DepartmentActionDto model)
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
                 await _unitOfWork.departmentRepository.AddAsync(department);
                var Count =await _unitOfWork.CompleteAsync();
                if (Count > 0)
                {
                    TempData["Massege"] = $"New Department has created";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int?id , string ViewName = "Details")
        {
            if (id is null) return BadRequest("Invalid Id");
            var department =await _unitOfWork.departmentRepository.GetAsync(id.Value);
            if (department == null) return NotFound(new { StatusCode = 400, Message = $"Department with id {id} Not Found" });
            var model = _mapper.Map<DepartmentActionDto>(department);
            return View(ViewName, model );
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int? id )
        {
            return await Details(id, "Edit");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id , DepartmentActionDto model)
        {
            if (ModelState.IsValid)
            {
                var department = _mapper.Map<Department>(model);
              
                department.Id = id;

               _unitOfWork.departmentRepository.Update(department);
                var Count =await _unitOfWork.CompleteAsync();

                if (Count > 0)
                {
                    TempData["Massege"] = $"Employee With Name {model.Name} Is Updated";
                    return RedirectToAction(nameof(Index));
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            return await Details(id, "Delete");
        }
        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int id, DepartmentActionDto model)
        {
            var department = _mapper.Map<Department>(model);
            department.Id = id;
            _unitOfWork.departmentRepository.Delete(department);
            var Count =await _unitOfWork.CompleteAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
