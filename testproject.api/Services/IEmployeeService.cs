using testproject.api.Models;

namespace testproject.api.Services
{
    public interface IEmployeeService
    {
        Task<Employee> GetById(int id);
        Task<bool> DeleteById(int id);
        Task<List<EmployeeDTO>> GetEmployees(int pNum);
        Task<int> Create(Employee employee);
        Task<int> Update(int Id, Employee employee);
        Task<bool> IsExist(string email);
    }
}
