using _41Demo_EntityFramework.DAL;
using _41Demo_EntityFramework.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace _41Demo_EntityFramework.Repositories
{
    public class EmpRepository : IEmpRepository
    {
        private IETDbContext _DbContext = null;
        public EmpRepository(IETDbContext context)
        {
            _DbContext = context;
        }

        public IEnumerable<Emp> GetAll()
        {
            // Select Query
            var result = _DbContext.emps.ToList();
            return result;
        }

        public Emp GetById(int id)
        {
            var result = _DbContext.emps.ToList().Find(e => e.Id == id);
            return result;
        }
        public void Add(Emp employee)
        {
            _DbContext.emps.Add(employee);
            _DbContext.SaveChanges();
        }

        public void Update(Emp employee)
        {
            var empToBeUpdated = _DbContext.emps.Find(employee.Id);

            empToBeUpdated.Name = employee.Name;
            empToBeUpdated.Address = employee.Address;

            _DbContext.SaveChanges();
        }
        
        public void Delete(int id)
        {
            var empToBeDeleted = _DbContext.emps.Find(id);

            _DbContext.emps.Remove(empToBeDeleted);
            _DbContext.SaveChanges();
        }
    }
}
