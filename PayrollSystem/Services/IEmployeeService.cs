using PayrollSystem.Models;

namespace PayrollSystem.Services
{
    // Interface — defines WHAT the service can do
    // Think of it as a contract or menu of available actions
    public interface IEmployeeService
    {
        List<Employee> GetAllEmployees();
        Employee GetEmployeeById(int id);
        bool AddEmployee(Employee employee);
        bool UpdateEmployee(Employee employee);
        bool DeleteEmployee(int id);
        List<Department> GetAllDepartments();
    }
}