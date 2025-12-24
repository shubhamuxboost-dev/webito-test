using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using testproject.api.Models;
using testproject.api.Repository;

namespace testproject.api.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeService(IEmployeeRepository repo)
        {
            _repo = repo;
        }
        public async Task<int> Create(Employee employee)
        {
            try
            {
               return await _repo.Create(employee);
            }
            catch
            {
                return 0;
            }
        }

        public async Task<bool> DeleteById(int id)
        {
            try
            {
                var emp = await _repo.GetById(id);
                if (emp != null) 
                {
                    return await _repo.DeleteById(emp);
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Employee> GetById(int id)
        {
            return await (_repo.GetById(id));
        }

        public async Task<List<EmployeeDTO>> GetEmployees(int pNum)
        {
           return await (_repo.GetEmployees(pNum));
        }

        public async Task<bool> IsExist(string email)
        {
            return await _repo.IsEmailUsed(email);
        }

        public async Task<int> Update(int Id,Employee employee)
        {
            var emp = await GetById(Id);
            if(emp != null && emp.Email == employee.Email)
            {
                return await _repo.Update(employee);
            }
            return 2;
        }
    }
}
