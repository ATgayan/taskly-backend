using MySql.Data.MySqlClient;

class TodoContext
{
    static void Main()
    {
        string connectionString = "server=localhost;port=3306;database=todo_db;user=root;password=;";
        
        using (var connection = new MySqlConnection(connectionString))
        {
            connection.Open();
            Console.WriteLine("Connected to MySQL!");

            // Example: Insert a todo
            var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO TodoItem (Title, Description, IsCompleted, DueDate)
                VALUES (@title, @desc, @completed, @due)
            ";
            insertCmd.Parameters.AddWithValue("@title", "Finish project");
            insertCmd.Parameters.AddWithValue("@desc", "Practice MySQL with .NET");
            insertCmd.Parameters.AddWithValue("@completed", false);
            insertCmd.Parameters.AddWithValue("@due", DateTime.Now);

            insertCmd.ExecuteNonQuery();

            // Example: Read data
            var selectCmd = connection.CreateCommand();
            selectCmd.CommandText = "SELECT * FROM TodoItem";

            using (var reader = selectCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]}: {reader["Title"]} - {reader["Description"]}");
                }
            }
        }
    }
}
