using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=.;Database=Week4;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        Console.Write("Enter a sentence: ");
        string sentence = Console.ReadLine();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT dbo.CountWords(@sentence)";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@sentence", sentence);

                int wordCount = (int)cmd.ExecuteScalar();

                Console.WriteLine($"Word Count: {wordCount}");
            }
        }
    }
}
