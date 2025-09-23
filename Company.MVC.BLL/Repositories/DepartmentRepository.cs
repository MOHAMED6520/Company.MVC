using Company.MVC.DAL.Data.Contexts;
using Company.MVC.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.MVC.BLL
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly CompanyDbContext _Context;
        public DepartmentRepository(CompanyDbContext context)
        {
            _Context = context;
        }
        public IEnumerable<Department> GetAll()
        {
            return _Context.Departments;
        }

        public Department? Get(int id)
        {
            return _Context.Departments.Find(id);
        }

        public int Add(Department model)
        {
            _Context.Departments.Add(model);
            return _Context.SaveChanges();
        }

        public int Update(Department model)
        {
            _Context.Departments.Update(model);
            return _Context.SaveChanges();
        }

        public int Delate(Department model)
        {
            _Context.Departments.Remove(model);
            return _Context.SaveChanges();
        }






    }
}
