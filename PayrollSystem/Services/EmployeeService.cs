using System.Data;
using Microsoft.Data.SqlClient;
using PayrollSystem.Data;
using PayrollSystem.Models;

namespace PayrollSystem.Services
{
    // This class IMPLEMENTS the interface — defines HOW each action works
    public class EmployeeService : IEmployeeService
    {
        private readonly DatabaseHelper _db;

        public EmployeeService(DatabaseHelper db)
        {
            _db = db;
        }

        // GET ALL EMPLOYEES
        public List<Employee> GetAllEmployees()
        {
            DataTable dt = _db.ExecuteStoredProcedure("sp_GetAllEmployees");
            List<Employee> employees = new List<Employee>();

            foreach (DataRow row in dt.Rows)
            {
                Employee emp = new Employee();
                emp.EmployeeID = Convert.ToInt32(row["EmployeeID"]);
                emp.FirstName = row["FirstName"]?.ToString() ?? "";
                emp.LastName = row["LastName"]?.ToString() ?? "";
                emp.Email = row["Email"]?.ToString() ?? "";
                emp.Phone = row["Phone"]?.ToString() ?? "";
                emp.BasicSalary = Convert.ToDecimal(row["BasicSalary"]);
                emp.DepartmentName = row["DepartmentName"]?.ToString() ?? "";
                emp.HireDate = Convert.ToDateTime(row["HireDate"]);
                emp.IsActive = Convert.ToBoolean(row["IsActive"]);

                employees.Add(emp);
            }

            return employees;
        }
        // GET SINGLE EMPLOYEE BY ID
        public Employee GetEmployeeById(int id)
        {
            SqlParameter[] parameters = {
        new SqlParameter("@EmployeeID", id)
    };

            DataTable dt = _db.ExecuteStoredProcedure("sp_GetEmployeeById", parameters);

            if (dt.Rows.Count == 0) return null!;

            DataRow row = dt.Rows[0];

            Employee emp = new Employee();
            emp.EmployeeID = Convert.ToInt32(row["EmployeeID"]);
            emp.FirstName = row["FirstName"]?.ToString() ?? "";
            emp.LastName = row["LastName"]?.ToString() ?? "";
            emp.Email = row["Email"]?.ToString() ?? "";
            emp.Phone = row["Phone"]?.ToString() ?? "";
            emp.BasicSalary = Convert.ToDecimal(row["BasicSalary"]);
            emp.DepartmentID = Convert.ToInt32(row["DepartmentID"]);
            emp.DepartmentName = row["DepartmentName"]?.ToString() ?? "";
            emp.HireDate = Convert.ToDateTime(row["HireDate"]);
            emp.IsActive = Convert.ToBoolean(row["IsActive"]);

            return emp;
        }

        // ADD NEW EMPLOYEE
        public bool AddEmployee(Employee emp)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@FirstName",    emp.FirstName),
                new SqlParameter("@LastName",     emp.LastName),
                new SqlParameter("@Email",        emp.Email),
                new SqlParameter("@Phone",        emp.Phone ?? ""),
                new SqlParameter("@HireDate",     emp.HireDate),
                new SqlParameter("@DepartmentID", emp.DepartmentID),
                new SqlParameter("@BasicSalary",  emp.BasicSalary)
            };

            return _db.ExecuteNonQuery("sp_InsertEmployee", parameters) > 0;
        }

        // UPDATE EMPLOYEE
        public bool UpdateEmployee(Employee emp)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@EmployeeID",   emp.EmployeeID),
                new SqlParameter("@FirstName",    emp.FirstName),
                new SqlParameter("@LastName",     emp.LastName),
                new SqlParameter("@Email",        emp.Email),
                new SqlParameter("@Phone",        emp.Phone ?? ""),
                new SqlParameter("@HireDate",     emp.HireDate),
                new SqlParameter("@DepartmentID", emp.DepartmentID),
                new SqlParameter("@BasicSalary",  emp.BasicSalary)
            };

            return _db.ExecuteNonQuery("sp_UpdateEmployee", parameters) > 0;
        }

        // DELETE (soft delete — sets IsActive = 0)
        public bool DeleteEmployee(int id)
        {
            SqlParameter[] parameters = {
                new SqlParameter("@EmployeeID", id)
            };

            return _db.ExecuteNonQuery("sp_DeleteEmployee", parameters) > 0;
        }

        // GET ALL DEPARTMENTS (for dropdown in form)
        public List<Department> GetAllDepartments()
        {
            DataTable dt = _db.ExecuteStoredProcedure("sp_GetAllDepartments");
            List<Department> departments = new List<Department>();

            foreach (DataRow row in dt.Rows)
            {
                departments.Add(new Department
                {
                    DepartmentID = Convert.ToInt32(row["DepartmentID"]),
                    DepartmentName = row["DepartmentName"].ToString()
                });
            }

            return departments;
        }
    }
}