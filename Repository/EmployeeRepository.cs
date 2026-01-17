using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EmployeeService.Models;
using EmployeeService.Database;
using EmployeeService.Repository;

namespace EmployeeService.Repository
{
    public class EmployeeRepository:IEmployeeRepository
    {
        //EmployeeDbContext e=new EmployeeDbContext();
        private readonly EmployeeDbContext _dbcontext;
        public EmployeeRepository(EmployeeDbContext dbcontext)
        {
            _dbcontext=dbcontext;
        }
        
        IEnumerable<Employee> IEmployeeRepository.getEmployees()

        {
            return _dbcontext.Employees.ToList();
            //throw new NotImplementedException();

        }

        int IEmployeeRepository.createEmployee(Employee e)

        {
            _dbcontext.Employees.Add(e);
            return _dbcontext.SaveChanges();
        //throw new NotImplementedException();

        }

        int IEmployeeRepository.updateEmployee(Employee e)

        {

        //throw new NotImplementedException();
        _dbcontext.Employees.Update(e);
        return _dbcontext.SaveChanges();

        }

        int IEmployeeRepository.deleteEmployee(int id)

        {
            var emp=_dbcontext.Employees.Find(id);
            _dbcontext.Employees.Remove(emp);
            return _dbcontext.SaveChanges();

        }

        Employee IEmployeeRepository.findEmployee(int id)

        {
            return _dbcontext.Employees.FirstOrDefault(e=>e.employeeId==id);
            //throw new NotImplementedException();

        }
    }
}