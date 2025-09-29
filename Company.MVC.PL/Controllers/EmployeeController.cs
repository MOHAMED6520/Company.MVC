using AutoMapper;
using Company.MVC.BLL;
using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace Company.MVC.PL.Controllers
{
    public class EmployeeController : Controller
    {
        //public Employee EmployeeMapping(EmployeeActionsDto employee )
        //{
        //     Employee _employee = new Employee
        //     {
        //         Name = employee.Name,
        //         Address = employee.Address,
        //         Age = employee.Age,
        //         CreateAt = employee.CreateAt,
        //         Email = employee.Email,
        //         HiringDate = employee.HiringDate,
        //         IsActive = employee.IsActive,
        //         IsDeleted = employee.IsDeleted,
        //         Phone = employee.Phone,
        //         Salary = employee.Salary,
        //         WorkForId=employee.WorkForId
        //     };
        //    return _employee;
        //}
        //public Employee EmployeeMapping(EmployeeActionsDto employee, int id)
        //{
        //    Employee _employee = new Employee
        //    {
        //        Id = id,
        //        Name = employee.Name,
        //        Address = employee.Address,
        //        Age = employee.Age,
        //        CreateAt = employee.CreateAt,
        //        Email = employee.Email,
        //        HiringDate = employee.HiringDate,
        //        IsActive = employee.IsActive,
        //        IsDeleted = employee.IsDeleted,
        //        Phone = employee.Phone,
        //        Salary = employee.Salary,
        //        WorkForId = employee.WorkForId
        //    };
        //    return _employee;
        //}

        private readonly IEmployeeRepository _employeeRepository;
        private readonly IDepartmentRepository _department;
        private readonly IMapper _mapper;

        public EmployeeController(IEmployeeRepository employee , IDepartmentRepository department , IMapper mapper)
        {
            _employeeRepository=employee;
            _department = department;
            _mapper = mapper;
        }
        [HttpGet]
        public IActionResult Index(string SearchInput)
        {
            IEnumerable<Employee> employees;
            if (SearchInput is not null)
            {
                employees = _employeeRepository.GetByName(SearchInput);
                return View(employees);
            }
            else
            {
                employees = _employeeRepository.GetAll();
                return View(employees);
            }
              
        }
        [HttpGet]
        public IActionResult Create()
        {
            ViewData["Department"] = _department.GetAll();
           return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeActionsDto model)
        {
            if (ModelState.IsValid)
            {
                var employee = _mapper.Map<Employee>(model);
              int result = _employeeRepository.Add(employee);
                if (result>0)
                {
                    TempData["Massege"] = "New Employee Is Created";
                    return RedirectToAction("Index");
                }
              
            }
            return View(model);
        }
        [HttpGet]
        public IActionResult Details(int?id , string ViewName = "Details")
        {
         
            if (id is null) return BadRequest("Invalid Id");
            var employee = _employeeRepository.Get(id.Value);
            if (employee == null)
                return NotFound(new {StatusCode = 400 , Message = $"Employee with id {id} Not Found" });
            var _employee = _mapper.Map<EmployeeActionsDto>(employee);
            return View( ViewName , _employee);
        }

        [HttpGet]
        public IActionResult Edit(int?id)
        {
            ViewData["Department"] = _department.GetAll();
            return Details(id , "Edit");
        }


        [HttpPost]
        public IActionResult Edit( [FromRoute]int id,EmployeeActionsDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                var employee = _mapper.Map<Employee>(employeeDto);
                employee.Id = id;
                var result = _employeeRepository.Update(employee);
                if (result > 0)
                {
                    TempData["Massege"] = $"Employee With Name {employeeDto.Name} Is Updated";
                    return RedirectToAction("Index");
                }
            }
            return View(employeeDto);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            return Details(id, "Delete");
        }

        [HttpPost]
        public IActionResult Delete([FromRoute] int id, EmployeeActionsDto employeeDto)
        {
            var employee = _mapper.Map<Employee>(employeeDto);
            employee.Id = id;
            var result = _employeeRepository.Delete(employee);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
            return View(employeeDto);
        }
    }
    
}
