using Microsoft.AspNetCore.Mvc;
using ContosoPizza.Models;
using MySql.Data.MySqlClient;

namespace ContosoPizza.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly string _connectionString = "server=localhost;port=3306;database=todo_db;user=root;password=;";

        // GET all todos
        [HttpGet("all")]
        public ActionResult<IEnumerable<TodoItem>> GetTodos()
        {   
            Console.WriteLine("✅ fetching todos...");
            var todos = new List<TodoItem>();
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var cmd = new MySqlCommand("SELECT * FROM TodoItem", connection);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        todos.Add(new TodoItem
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Description = reader["Description"].ToString(),
                            IsCompleted = Convert.ToBoolean(reader["IsCompleted"]),
                            
                           
                           
                        });
                    }
                }
            }

            return Ok(todos);
        }

        // POST new todo
        [HttpPost("create")]
        public ActionResult<TodoItem> AddTodo([FromBody] TodoItem todo)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var cmd = new MySqlCommand(
                    "INSERT INTO TodoItem (Title, Description, IsCompleted, DueDate) VALUES (@title, @desc, @completed, @due); SELECT LAST_INSERT_ID();",
                    connection
                );
                cmd.Parameters.AddWithValue("@title", todo.Title);
                cmd.Parameters.AddWithValue("@desc", todo.Description);
                cmd.Parameters.AddWithValue("@completed", todo.IsCompleted);
                cmd.Parameters.AddWithValue("@due", todo.DateTime);

                todo.Id = Convert.ToInt32(cmd.ExecuteScalar());
            }

            return Ok(todo);
        }

        // PUT update todo
        [HttpPut("update/{id}")]
        public IActionResult UpdateTodo(int id, [FromBody] TodoItem updatedTodo)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var cmd = new MySqlCommand(
                    "UPDATE TodoItem SET Title=@title, Description=@desc, IsCompleted=@completed, DueDate=@due WHERE Id=@id",
                    connection
                );
                cmd.Parameters.AddWithValue("@title", updatedTodo.Title);
                cmd.Parameters.AddWithValue("@desc", updatedTodo.Description);
                cmd.Parameters.AddWithValue("@completed", updatedTodo.IsCompleted);
                cmd.Parameters.AddWithValue("@due", updatedTodo.DateTime);
                cmd.Parameters.AddWithValue("@id", id);

                var rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound();
            }

            return Ok(updatedTodo);
        }

        // DELETE todo
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteTodo(int id)
        {
            using (var connection = new MySqlConnection(_connectionString))
            {
                connection.Open();
                var cmd = new MySqlCommand("DELETE FROM TodoItem WHERE Id=@id", connection);
                cmd.Parameters.AddWithValue("@id", id);

                var rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound();
            }

            return NoContent();
        }
    }
}
