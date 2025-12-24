using testproject.api.Models;

namespace testproject.api.Repository
{
    public interface IEmployeeRepository
    {
        Task<Employee> GetById(int id);
        Task<bool> DeleteById(Employee employee);
        Task<List<EmployeeDTO>> GetEmployees(int pNum);
        Task<int> Create(Employee employee);
        Task<int> Update(Employee employee);
        Task<bool> IsEmailUsed(string Email);
    }
}
