using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;
using TechApi.Models;

namespace TechApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


  
    
    public class CustomerController : ControllerBase

    {
        [HttpPost]
        public IActionResult SaveCustomerData(CustomerRequestDto CustomerRequestDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_SaveCustomerDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            command.Parameters.AddWithValue("@CustomerId", CustomerRequestDto.CustomerId );
            command.Parameters.AddWithValue("@FirstName", CustomerRequestDto.FirstName);
            command.Parameters.AddWithValue("@LastName", CustomerRequestDto.LastName);
            command.Parameters.AddWithValue("@Email", CustomerRequestDto.Email);
            command.Parameters.AddWithValue("@Mobile", CustomerRequestDto.Mobile);
            command.Parameters.AddWithValue("@RegistrationDate", CustomerRequestDto.RegistrationDate);
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
            return Ok();
        }
        [HttpGet]
        public IActionResult GetCustomerData()
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_GetCustomerDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            List<CustomerDto> response = new List<CustomerDto>();
            using (SqlDataReader sqlDataReader = command.ExecuteReader())
            {
                while (sqlDataReader.Read())
                {
                    CustomerDto customerDto = new CustomerDto();
                    customerDto.CustomerId = Convert.ToInt32(sqlDataReader["CustomerId"]);
                    customerDto.FirstName = Convert.ToString(sqlDataReader["FirstName"]);
                    customerDto.LastName = Convert.ToString(sqlDataReader["LastName"]);
                    customerDto.Email = Convert.ToString(sqlDataReader["Email"]);
                    customerDto.Mobile = Convert.ToString(sqlDataReader["Mobile"]);
                    customerDto.RegistrationDate = Convert.ToDateTime(sqlDataReader["RegistrationDate"]);
                    response.Add(customerDto);
                }
                connection.Close();
                return Ok(JsonConvert.SerializeObject(response));
          }   
        }
        [HttpDelete]
        public IActionResult DeleteCustomerData(int @CustomerId)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_DeleteCustomerDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@CustomerId", CustomerId);
            command.ExecuteNonQuery();
            connection.Close();

            return Ok();
        }

        [HttpPut]
        public IActionResult UpdateCustomerDetails(CustomerRequestDto CustomerRequestDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_UpdateCustomerDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            command.Parameters.AddWithValue("@CustomerId", CustomerRequestDto.CustomerId);
            command.Parameters.AddWithValue("@FirstName", CustomerRequestDto.FirstName);
            command.Parameters.AddWithValue("@LastName",CustomerRequestDto.LastName);
            command.Parameters.AddWithValue("@Email", CustomerRequestDto.Email);
            command.Parameters.AddWithValue("@Mobile", CustomerRequestDto.Mobile);
            command.Parameters.AddWithValue("@RegistrationDate", CustomerRequestDto.RegistrationDate);


            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();


            return Ok();
        }
    }
    
}
