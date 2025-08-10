using System.Collections.Generic;
using System.Linq;
using EmployeeApp.Models;
using EmployeeApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApp.Repositories.Employees
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private AppDbContext _context;
        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }
        public Employee GetById(string id)
        {
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }
    }
}