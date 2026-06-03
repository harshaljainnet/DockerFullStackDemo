using DockerFullStackDemo.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace DockerFullStackDemo.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public EmployeesController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public List<Employee> GetEmployees()
        {
            // intentionally fail this code so we can understand how to debug using docker logs
            // var number = Convert.ToInt32("This is NOT a number");

            List<Employee> employees = new List<Employee>();

            string connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using SqlConnection connection =
                new SqlConnection(connectionString);

            connection.Open();

            string query = "SELECT Id, Name, Department FROM Employees";

            using SqlCommand command =
                new SqlCommand(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                employees.Add(new Employee
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString()
                });
            }

            return employees;
        }
    }
}
