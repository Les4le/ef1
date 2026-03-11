namespace ConsoleApp22
{
    public class Program
    {
        static string connectionString =
        "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LibraryDB;Integrated Security=True";

        static void Main()
        {
            CreateTable();
            InsertData();
            SearchByAuthor();

            Console.WriteLine("Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void CreateTable()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Books' AND xtype='U')
            CREATE TABLE Books (
                Id INT PRIMARY KEY IDENTITY,
                Title NVARCHAR(100),
                Author NVARCHAR(100),
                Year INT
            )";

                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();

                Console.WriteLine("Таблиця створена або вже існує.");
            }
        }

        static void InsertData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
            INSERT INTO Books (Title, Author, Year) VALUES
            ('1984', 'George Orwell', 1949),
            ('Animal Farm', 'George Orwell', 1945),
            ('The Hobbit', 'J.R.R. Tolkien', 1937)";

                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Дані додані.");
                }
                catch
                {
                    Console.WriteLine("Дані вже існують.");
                }
            }
        }

        static void SearchByAuthor()
        {
            Console.Write("Введіть автора для пошуку: ");
            string author = Console.ReadLine();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT Title, Year FROM Books WHERE Author = @author";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@author", author);

                SqlDataReader reader = command.ExecuteReader();

                Console.WriteLine("\nРезультати пошуку:");

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Title"]} ({reader["Year"]})");
                }
            }
        }
    }
}
