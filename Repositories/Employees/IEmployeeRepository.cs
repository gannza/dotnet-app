using System.Collections.Generic;
using EmployeeApp.Models;
namespace EmployeeApp.Repositories.Employees
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(string id);
    }
}