using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=.;Database=Week4;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        Console.Write("Enter Employee ID to delete: ");
        if (!int.TryParse(Console.ReadLine(), out int empId))
        {
            Console.WriteLine("Invalid Employee ID.");
            return;
        }

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand("DeleteEmployee", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeID", empId);

                conn.InfoMessage += (sender, e) =>
                {
                    Console.WriteLine("SQL Message: " + e.Message);
                };

                cmd.ExecuteNonQuery();
            }
        }
    }
}
