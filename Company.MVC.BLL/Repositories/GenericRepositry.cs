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
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            if (typeof(T) == typeof(Employee))
            {
                return (IEnumerable<T>)await _Context.Employees.Include(E => E.WorkFor).ToListAsync();
            }
            return _Context.Set<T>();
        }

        public async Task<T?> GetAsync(int id)
        {
            return await _Context.Set<T>().FindAsync(id);
        }

        public async Task AddAsync(T model)
        {
           await _Context.Set<T>().AddAsync(model);
        }

        public void Update(T model)
        {
            _Context.Set<T>().Update(model);
        }

        public void Delete(T model)
        {
            _Context.Set<T>().Remove(model);
        }
    }
}
