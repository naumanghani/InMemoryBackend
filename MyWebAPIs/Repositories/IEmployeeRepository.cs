using MyWebAPIs.Models;

namespace MyWebAPIs.Repositories
{

        public interface IEmployeeRepository
        {
            IEnumerable<Employee> GetAll();
            Employee? GetById(int id);
            Employee Add(Employee employee);
            bool Update(Employee employee);
            bool Delete(int id);
        }
    
}
