using System.Collections.Concurrent;
using MyWebAPIs.Models;

namespace MyWebAPIs.Repositories
{
    public class InMemoryEmployeeRepository : IEmployeeRepository
    {
        private readonly ConcurrentDictionary<int, Employee> _employees = new();
        private int _nextId = 1;

        public InMemoryEmployeeRepository()
        {
            // Seed some initial data for testing
            Add(new Employee { Code = "EMP001", Name = "Alice Smith" });
            Add(new Employee { Code = "EMP002", Name = "Bob Jones" });
        }

        public IEnumerable<Employee> GetAll() => _employees.Values;

        public Employee? GetById(int id)
        {
            _employees.TryGetValue(id, out var employee);
            return employee;
        }

        public Employee Add(Employee employee)
        {
            employee.Id = _nextId++;
            _employees[employee.Id] = employee;
            return employee;
        }

        public bool Update(Employee employee)
        {
            if (!_employees.ContainsKey(employee.Id)) return false;

            _employees[employee.Id] = employee;
            return true;
        }

        public bool Delete(int id)
        {
            return _employees.TryRemove(id, out _);
        }
    }
}
