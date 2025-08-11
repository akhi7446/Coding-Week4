using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string connectionString = "Server=.;Database=Week4;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;";

        Console.Write("Enter Employee ID: ");
        int empId = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Experience (years): ");
        int exp = int.Parse(Console.ReadLine());

        Console.Write("Enter Salary: ");
        int salary = int.Parse(Console.ReadLine());

        Console.Write("Enter Department Name: ");
        string dept = Console.ReadLine();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            using (SqlCommand cmd = new SqlCommand("AddOrUpdateEmployee", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeID", empId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Exp", exp);
                cmd.Parameters.AddWithValue("@Salary", salary);
                cmd.Parameters.AddWithValue("@DepartmentName", dept);
                conn.InfoMessage += (sender, e) =>
                {
                    Console.WriteLine("SQL Message: " + e.Message);
                };

                cmd.ExecuteNonQuery();
            }
        }
    }
}
