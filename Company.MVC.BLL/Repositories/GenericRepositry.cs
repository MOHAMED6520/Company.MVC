using Company.MVC.BLL.Interfaces;
using Company.MVC.DAL.Data.Contexts;
using Company.MVC.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Company.MVC.BLL.Repositories
{
    public class GenericRepositry<T>:IGenericRepositry<T> where T : BaseEntity
    {
        private readonly CompanyDbContext _Context;
        public GenericRepositry(CompanyDbContext context)
        {
            _Context = context;
        }
        public IEnumerable<T> GetAll()
        {
            if (typeof(T) == typeof(Employee))
            {
                return (IEnumerable<T>)_Context.Employees.Include(E => E.WorkFor);
            }
            return _Context.Set<T>();
        }

        public T? Get(int id)
        {
            return _Context.Set<T>().Find(id);
        }

        public int Add(T model)
        {
            _Context.Set<T>().Add(model);
            return _Context.SaveChanges();
        }

        public int Update(T model)
        {
            _Context.Set<T>().Update(model);
            return _Context.SaveChanges();
        }

        public int Delete(T model)
        {
            _Context.Set<T>().Remove(model);
            return _Context.SaveChanges();
        }
    }
}
