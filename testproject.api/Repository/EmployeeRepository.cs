using Microsoft.EntityFrameworkCore;
using System.Linq;
using testproject.api.Data;
using testproject.api.Models;

namespace testproject.api.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly AppDbContext _dbContext;
        public EmployeeRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<int> Create(Employee employee)
        {
            try
            {
                await _dbContext.Employees.AddAsync(employee);
                await _dbContext.SaveChangesAsync();
                return employee.Id;
            }
            catch (Exception ex) 
            {
                //logging
                return 0;
            }
        }

        public async Task<bool> DeleteById(Employee employee)
        {
            try
            {
                _dbContext.Employees.Remove(employee);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                //logging
                return false;
            }
        }

        public async Task<Employee> GetById(int id)
        {
            return await _dbContext.Employees.Where(x=>x.Id == id).FirstOrDefaultAsync();    
        }

        public async Task<List<EmployeeDTO>> GetEmployees(int pNum)
        {
            int pagesize = 10;
            return await _dbContext.Employees.Take(pagesize).Skip(pagesize* (pNum-1))
                .Select( x=>
                 new EmployeeDTO(){
                     FirstName = x.FirstName, LastName = x.LastName , Email = x.Email , JoiningDate = x.JoiningDate
                 }
                ).ToListAsync();
        }

        public async Task<bool> IsEmailUsed(string Email)
        {
            return await _dbContext.Employees.AnyAsync();
        }

        public async Task<int> Update(Employee employee)
        {
            _dbContext.Employees.Update(employee);
            await _dbContext.SaveChangesAsync();
            return employee.Id;
        }
    }
}
