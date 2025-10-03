using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.MVC.BLL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CompanyDbContext _context;

        public IEmployeeRepository EmployeeRepository { get; }

        public IDepartmentRepository departmentRepository { get; }

        public UnitOfWork(CompanyDbContext context)
        {
           EmployeeRepository = new EmployeeRepository(context);
           departmentRepository = new DepartmentRepository(context);
            _context = context;
        }
        public async Task<int> CompleteAsync()
        {
           return await _context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync()
        {
            await _context.DisposeAsync();
        }
    }
}
