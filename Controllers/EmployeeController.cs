using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EmployeeService.Repository;
using EmployeeService.Models;

namespace EmployeeService.Controllers
{
    [ApiController]
    //[Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _repo;
        public EmployeeController(IEmployeeRepository repo)
        {
            _repo=repo;
        }
        //IEmployeeRepository repo=new EmployeeRepository();
    //Now create the end point for get, post, put, delete strongly recommended attribute routing
        [HttpGet] //Http verbs or selector =>HttpPost, HttpPut
        [Route("get")]
        public IActionResult Fetch()
        {
            var emp=_repo.getEmployees();
            return Ok(emp);
        }
        [HttpGet]
        [Route("get/{id}")]
        public IActionResult GetStudent(int id)
        {
            var emp=_repo.findEmployee(id);
            if(emp!=null)
            {
                return Ok(emp);
            }
            return Ok("No record found");
        }

        [HttpPost]
        [Route("Add")]
        public IActionResult AddStudent(Employee e)
        {
            var x=_repo.createEmployee(e);
            if(x>0)
            {
                return Ok("Added Successfully");
            }
            else
            {
                Ok("Not Added");
            }
            return Ok(x);
        }

        [HttpDelete]
        [Route("Delete/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var x=_repo.deleteEmployee(id);
            if(x>0)
            {
                return Ok("Deleted Successfully");
            }
            else
            {
                Ok("Not Deleted");
            }
            return Ok(x);
        }

        [HttpPut]
        [Route("Update")]
        public IActionResult Update(Employee e)
        {
            var x=_repo.updateEmployee(e);
            if(x>0)
            {
                return Ok("Updated Successfully");
            }
            else
            {
                BadRequest("Not Added");
            }
            return Ok(x);
        }
    }
}