using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Data.Contexts;
using Company.MVC.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.MVC.BLL.Repositories
{
    public class EmployeeRepository :GenericRepositry<Employee>, IEmployeeRepository
    {
        private readonly CompanyDbContext _Context;

        public EmployeeRepository(CompanyDbContext context):base(context)
        {
            _Context = context;
        }

        public IEnumerable<Employee> GetByName(string Name)
        {
            return _Context.Employees.Where(E => E.Name.ToLower().Contains(Name.ToLower()));

        }
    }
}
