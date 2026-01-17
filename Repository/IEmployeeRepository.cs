using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;

namespace EmployeeService.Repository
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> getEmployees();

        int createEmployee(Employee e);

        int updateEmployee(Employee e);

        int deleteEmployee(int id);

        Employee findEmployee(int id);
    }
}