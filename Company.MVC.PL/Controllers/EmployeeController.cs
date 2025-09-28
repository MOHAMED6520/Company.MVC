using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;

namespace Company.MVC.PL.Controllers
{
    public class EmployeeController : Controller
    {
        public Employee EmployeeMapping(EmployeeActionsDto employee )
        {
             Employee _employee = new Employee
             {
                 Name = employee.Name,
                 Address = employee.Address,
                 Age = employee.Age,
                 CreateAt = employee.CreateAt,
                 Email = employee.Email,
                 HiringDate = employee.HiringDate,
                 IsActive = employee.IsActive,
                 IsDeleted = employee.IsDeleted,
                 Phone = employee.Phone,
                 Salary = employee.Salary
             };
            return _employee;
        }
        public Employee EmployeeMapping(EmployeeActionsDto employee, int id)
        {
            Employee _employee = new Employee
            {
                Id = id,
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                CreateAt = employee.CreateAt,
                Email = employee.Email,
                HiringDate = employee.HiringDate,
                IsActive = employee.IsActive,
                IsDeleted = employee.IsDeleted,
                Phone = employee.Phone,
                Salary = employee.Salary
            };
            return _employee;
        }

        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employee)
        {
            _employeeRepository=employee;
        }
        [HttpGet]
        public IActionResult Index()
        {
           IEnumerable<Employee> employees = _employeeRepository.GetAll();
            return View(employees);
        }
        [HttpGet]
        public IActionResult Create()
        {
           return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(EmployeeActionsDto employee)
        {
            if (ModelState.IsValid)
            {

              int result = _employeeRepository.Add(EmployeeMapping(employee));
                return RedirectToAction("Index");
            }
            return View(employee);
        }
        [HttpGet]
        public IActionResult Details(int?id , string ViewName = "Details")
        {
         
            if (id is null) return BadRequest("Invalid Id");
            var employee = _employeeRepository.Get(id.Value);
            if (employee == null)
                return NotFound(new {StatusCode = 400 , Message = $"Employee with id {id} Not Found" });

            EmployeeActionsDto _employee = new EmployeeActionsDto
            {
                Name = employee.Name,
                Address = employee.Address,
                Age = employee.Age,
                CreateAt = employee.CreateAt,
                Email = employee.Email,
                HiringDate = employee.HiringDate,
                IsActive = employee.IsActive,
                IsDeleted = employee.IsDeleted,
                Phone = employee.Phone,
                Salary = employee.Salary
            };
            return View( ViewName , _employee);
        }

        [HttpGet]
        public IActionResult Edit(int?id)
        {

            return Details(id , "Edit");
        }


        [HttpPost]
        public IActionResult Edit( [FromRoute]int id,EmployeeActionsDto employeeDto)
        {
            if (ModelState.IsValid)
            {
                Employee _employee = EmployeeMapping(employeeDto,id);
                var result = _employeeRepository.Update( _employee );
                if (result > 0)
                {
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
                Employee _employee = EmployeeMapping(employeeDto, id);
                var result = _employeeRepository.Delete(_employee);
                if (result > 0)
                {
                    return RedirectToAction("Index");
                }
            return View(employeeDto);
        }
    }
    
}
