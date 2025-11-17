using System;
using System.Data;
using System.Configuration;
using MySql.Data.MySqlClient;

namespace PayrollWinForms
{
    public class EmployeeRepository
    {
        private readonly string _connString;

        public EmployeeRepository()
        {
            
            _connString = ConfigurationManager.ConnectionStrings["PayrollMySql"].ConnectionString;
        }

       
        public EmployeeRepository(string connString)
        {
            _connString = connString;
        }

     
        public bool TestConnection(out string message)
        {
            try
            {
                using (var con = new MySqlConnection(_connString))
                {
                    con.Open();
                    using (var cmd = new MySqlCommand("SELECT 1", con))
                    {
                        var val = cmd.ExecuteScalar();
                        message = "Connection OK";
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }

        
        public bool Exists(int employeeId)
        {
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                using (var cmd = new MySqlCommand("SELECT COUNT(1) FROM employees WHERE employee_id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    var result = Convert.ToInt32(cmd.ExecuteScalar());
                    return result > 0;
                }
            }
        }

      
        public void Add(Employee e)
        {
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                string sql = @"INSERT INTO employees
                               (employee_id, first_name, last_name, department, salary)
                               VALUES (@id, @fn, @ln, @dept, @sal)";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", e.Employee_ID);
                    cmd.Parameters.AddWithValue("@fn", e.First_Name);
                    cmd.Parameters.AddWithValue("@ln", e.Last_Name);
                    cmd.Parameters.AddWithValue("@dept", e.Department);
                    cmd.Parameters.AddWithValue("@sal", e.Salary);
                    cmd.ExecuteNonQuery();
                }
            }
        }

      
        public DataTable GetAll(string orderBySalary = "ASC")
        {
            var dt = new DataTable();
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                
                var order = orderBySalary?.ToUpper() == "DESC" ? "DESC" : "ASC";
                string sql = $"SELECT employee_id AS EmployeeID, first_name AS FirstName, last_name AS LastName, department AS Department, salary AS Salary FROM employees ORDER BY Salary {order}";
                using (var da = new MySqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

      
        public bool Update(Employee e)
        {
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                string sql = @"UPDATE employees
                       SET first_name = @fn,
                           last_name  = @ln,
                           department = @dept,
                           salary     = @sal
                       WHERE employee_id = @id";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@fn", e.First_Name);
                    cmd.Parameters.AddWithValue("@ln", e.Last_Name);
                    cmd.Parameters.AddWithValue("@dept", e.Department);
                    cmd.Parameters.AddWithValue("@sal", e.Salary);
                    cmd.Parameters.AddWithValue("@id", e.Employee_ID);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        
        public DataTable GetDepartmentStats()
        {
            var dt = new DataTable();
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                string sql = @"
            SELECT department AS Department,
                   COUNT(*) AS Number_of_Employees,
                   MIN(salary) AS Min_Salary,
                   MAX(salary) AS Max_Salary,
                   ROUND(AVG(salary),2) AS Avg_Salary
            FROM employees
            GROUP BY department
            ORDER BY Number_of_Employees DESC";
                using (var da = new MySqlDataAdapter(sql, con))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

      
        public bool Delete(int employeeId)
        {
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                using (var cmd = new MySqlCommand("DELETE FROM employees WHERE employee_id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }


        
        public Employee GetById(int employeeId)
        {
            using (var con = new MySqlConnection(_connString))
            {
                con.Open();
                string sql = @"SELECT employee_id, first_name, last_name, department, salary
                       FROM employees WHERE employee_id = @id LIMIT 1";
                using (var cmd = new MySqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", employeeId);
                    using (var rdr = cmd.ExecuteReader())
                    {
                        if (!rdr.Read())
                            return null;

                        return new Employee
                        {
                            Employee_ID = Convert.ToInt32(rdr["employee_id"]),
                            First_Name = rdr["first_name"].ToString(),
                            Last_Name = rdr["last_name"].ToString(),
                            Department = rdr["department"].ToString(),
                            Salary = Convert.ToDecimal(rdr["salary"])
                        };
                    }
                }
            }
        }

    }
}
