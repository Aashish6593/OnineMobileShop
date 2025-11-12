using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Data.SqlClient;
using TechApi.Models;

namespace TechApi.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        [HttpPost]
        public IActionResult SaveInventoryData(Inventory InventoryDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_SaveInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            command.Parameters.AddWithValue("@ProductId", InventoryDto.ProductId);
            command.Parameters.AddWithValue("@ProductName", InventoryDto.ProductName);
            command.Parameters.AddWithValue("@StockAvailable", InventoryDto.StockAvailable);
            command.Parameters.AddWithValue("@ReorderStock", InventoryDto.ReorderStock);
            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();
            return Ok(new { message = "Saved Successfully" });
        }

        [HttpGet]
        public IActionResult GetInventoryData()
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_GetInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();

            List<InventoryDto> response = new List<InventoryDto>();

            using (SqlDataReader sqlDataReader = command.ExecuteReader()) 
            {
                while( sqlDataReader.Read())

                {
                    InventoryDto inventoryDto = new InventoryDto();
                    inventoryDto.ProductId = Convert.ToInt32(sqlDataReader["ProductId"]);
                    inventoryDto.ProductName =Convert .ToString (sqlDataReader["ProductName"]);
                    inventoryDto.StockAvailable = Convert.ToInt32(sqlDataReader["StockAvailable"]);
                    inventoryDto.ReorderStock = Convert.ToInt32(sqlDataReader["ReorderStock"]);
                    response.Add(inventoryDto);

                }

            }
            connection.Close();

            return Ok(JsonConvert.SerializeObject(response));
        }


        [HttpDelete]
        public IActionResult DeleteInventoryData(int @ProductId)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_DeleteInventoryDetails",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            connection.Open();
            command.Parameters.AddWithValue("@ProductId", ProductId);
            command.ExecuteNonQuery();
            connection.Close();
   

            return Ok();
        }
        [HttpPut]
        public IActionResult UpdateInventoryData(Inventory InventoryDto)
        {
            SqlConnection connection = new SqlConnection
            {
                ConnectionString = "Server=.\\SQL19; Database=techDb; Trusted_Connection= True; MultipleActiveResultSets=True; "
            };
            SqlCommand command = new SqlCommand
            {
                CommandText = "sp_UpdateInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = connection
            };
            command.Parameters.AddWithValue("@ProductId", InventoryDto.ProductId);
            command.Parameters.AddWithValue("@ProductName", InventoryDto.ProductName);
            command.Parameters.AddWithValue("@StockAvailable", InventoryDto.StockAvailable);
            command.Parameters.AddWithValue("@ReorderStock", InventoryDto.ReorderStock);


            connection.Open();
            command.ExecuteNonQuery();
            connection.Close();


            return Ok();
        }




    }
}
