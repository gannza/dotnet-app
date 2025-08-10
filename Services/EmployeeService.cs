using System.Collections.Generic;
using EmployeeApp.Models;
using EmployeeApp.Repositories.Employees;

namespace EmployeeApp.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Employee> GetAllEmployees()
        {
            return _repository.GetAll();
        }

        public Employee GetEmployeeById(string id)
        {
            return _repository.GetById(id);
        }
    }
}
