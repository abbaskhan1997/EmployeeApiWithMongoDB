using EmployeeApiWithMongoDB.Models;
using EmployeeApiWithMongoDB.Models.Dtos;
using EmployeeApiWithMongoDB.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace EmployeeApiWithMongoDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeService _employeeService;

        public EmployeesController(EmployeeService employeeService)
        {
            _employeeService = employeeService;

        }
        //Get
        [HttpGet]
        public async Task<ActionResult<List<Employee>>> Get ()
        {
            try
            {
                return await _employeeService.GetAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        //Get by id
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> Get(string id)
        {
      try { 
            var employee = await _employeeService.GetAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return employee;
          }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //Post
        [HttpPost]
        public async Task<IActionResult> Post (CreateEmployeeDto dto)
        {
            try
            {
                var employee = new Employee
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Department = dto.Department,
                    Phone = dto.Phone,
                    Salary = dto.Salary
                };

                await _employeeService.CreateAsync(employee);

                return CreatedAtAction(nameof(Get), new { id = employee.Id }, employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //Put
        [HttpPut("{id}")]
        public async Task<IActionResult> Put (string id, UpdateEmployeeDto dto)
        {
            try
            {
                var employee = await _employeeService.GetAsync(id);

                if (employee == null)
                {
                    return NotFound();
                }

                employee.Name = dto.Name;
                employee.Email = dto.Email;
                employee.Department = dto.Department;
                employee.Phone = dto.Phone;
                employee.Salary = dto.Salary;

                await _employeeService.UpdateAsync(id, employee);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        //Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (string id)
        {
            try
            {
                var employee = await _employeeService.GetAsync(id);
                if (employee == null)
                {
                    return NotFound();
                }
                await _employeeService.RemoveAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        }
}