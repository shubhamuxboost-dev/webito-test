using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using testproject.api.Models;
using testproject.api.Services;

namespace testproject.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _empService;
        public EmployeeController(IEmployeeService empService)
        {
            _empService = empService;
        }

        [HttpGet]
        [Route("/{Id}")]
        public async Task<IActionResult> GetById(int Id)
        {
            try
            {
                var emp = await _empService.GetById(Id);
                if (emp == null) 
                {
                    return new StatusCodeResult(StatusCodes.Status204NoContent);
                }
                return new OkObjectResult(emp);
            }
            catch (Exception ex) 
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        [Route("/create")]
        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if(await _empService.IsExist(emp.Email))
                    {
                        return new OkObjectResult(new { message = "email already used" });
                    }
                    var result = await _empService.Create(emp);
                    if(result > 0)
                    {
                        return new StatusCodeResult(StatusCodes.Status201Created);
                    }
                    return new OkObjectResult(new {message= "unable to create new employee"});
                }
                return new OkObjectResult(new { message = "Invalid data inputs" });
            }
            catch (Exception ex) 
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        [Route("/{Id}/update")]
        [HttpPost]
        public async Task<IActionResult> Update(int Id,Employee emp)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (await _empService.IsExist(emp.Email))
                    {
                        return new OkObjectResult(new { message = "email already used" });
                    }
                    var result = await _empService.Update(Id,emp);
                    if (result > 0)
                    {
                        return new OkObjectResult(new { message = "details updated" });
                    }
                    return new OkObjectResult(new { message = "unable to update employee" });
                }
                return new OkObjectResult(new { message = "Invalid data inputs" });
            }
            catch (Exception ex)
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        [Route("/{Id}")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int Id)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = await _empService.DeleteById(Id);
                    if (result)
                    {
                        return new OkResult();
                    }
                    return new OkObjectResult(new { message = "unable to delete employee or employee not found" });
                }
                return new OkObjectResult(new { message = "Invalid data inputs" });
            }
            catch (Exception ex)
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
        [HttpGet]
        [Route("/getall")]
        public async Task<IActionResult> GetEmployess(int p)
        {
            try
            {
                p = p == 0 ? 1 : p;
                var result = await _empService.GetEmployees(p);
                return new OkObjectResult( result);
            }
            catch (Exception ex)
            {
                return new StatusCodeResult(StatusCodes.Status500InternalServerError);
            }
        }
    }
}
