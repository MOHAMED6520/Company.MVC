using AutoMapper;
using Company.MVC.BLL;
using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Company.MVC.PL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using System.Threading.Tasks;

namespace Company.MVC.PL.Controllers
{
    public class EmployeeController : Controller
    {
   

        //private readonly IEmployeeRepository _employeeRepository;
        //private readonly IDepartmentRepository _department;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public EmployeeController(/*IEmployeeRepository employee , IDepartmentRepository department*/ IUnitOfWork unitOfWork, IMapper mapper)
        {
            //_employeeRepository=employee;
            //_department = department;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string SearchInput)
        {
            IEnumerable<Employee> employees;
            if (SearchInput is not null)
            {
                employees = _unitOfWork.EmployeeRepository.GetByName(SearchInput);
                return View(employees);
            }
            else 
            {
                employees =await _unitOfWork.EmployeeRepository.GetAllAsync();
                return View(employees);
            }
              
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewData["Department"] =await _unitOfWork.departmentRepository.GetAllAsync();
           return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeActionsDto model)
        {
            if (ModelState.IsValid)
            {
                if (model.Image is not null)
                {
                    model.ImageName = DocumentSettings.UploadFile(model.Image, "Images");
                }
                var employee = _mapper.Map<Employee>(model);
                await _unitOfWork.EmployeeRepository.AddAsync(employee);
                int result =await _unitOfWork.CompleteAsync();
                if (result>0)
                {
                    TempData["Massege"] = "New Employee Is Created";
                    return RedirectToAction("Index");
                }
              
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int?id , string ViewName = "Details")
        {
         
            if (id is null) return BadRequest("Invalid Id");
            var employee =await _unitOfWork.EmployeeRepository.GetAsync(id.Value);
            if (employee == null)
                return NotFound(new {StatusCode = 400 , Message = $"Employee with id {id} Not Found" });
            var _employee = _mapper.Map<EmployeeActionsDto>(employee);
            return View( ViewName , _employee);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int?id)
        {
            ViewData["Department"] =await _unitOfWork.departmentRepository.GetAllAsync();
            return await Details(id , "Edit");
        }


        [HttpPost]
        public async Task<IActionResult> Edit( [FromRoute]int id,EmployeeActionsDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                if(employeeDto.Image is not null)
                {
                    if (employeeDto.ImageName is not null)
                        DocumentSettings.DeleteFile(employeeDto.ImageName, "Images");
                    employeeDto.ImageName = DocumentSettings.UploadFile(employeeDto.Image, "Images");
                }
               
                var employee = _mapper.Map<Employee>(employeeDto);
                employee.Id = id;
                 _unitOfWork.EmployeeRepository.Update(employee);
                var result = await _unitOfWork.CompleteAsync();
                if (result > 0)
                {
                    TempData["Massege"] = $"Employee With Name {employeeDto.Name} Is Updated";
                    return RedirectToAction("Index");
                }
            }
            return View(employeeDto);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            return await Details(id, "Delete");
        }

        [HttpPost]
        public async Task<IActionResult> Delete([FromRoute] int id, EmployeeActionsDto employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            employee.Id = id;
             _unitOfWork.EmployeeRepository.Delete(employee);
            var result =await _unitOfWork.CompleteAsync();
            if (result > 0)
                {
                    if (employeeDto.ImageName is not null)
                        DocumentSettings.DeleteFile(employeeDto.ImageName, "Images");
                return RedirectToAction("Index");
                }
            return View(employeeDto);
        }
    }
    
}
