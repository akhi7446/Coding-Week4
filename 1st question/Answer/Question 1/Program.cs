using System;
using Microsoft.Data.SqlClient;

namespace Week4App
{
    class Program
    {
        static string GetConnectionString()
        {
            return @"server=.;database=Week4;integrated security=true;TrustServerCertificate=true";
        }

        static void Main(string[] args)
        {
            string choice = "y";
            while (choice.ToLower() == "y")
            {
                Console.WriteLine("\n1. View Employees");
                Console.WriteLine("2. Add Employee");
                Console.WriteLine("3. Delete Employee");
                Console.Write("Enter choice: ");
                int c = int.Parse(Console.ReadLine());

                if (c == 1) GetEmployees();
                else if (c == 2) AddEmployee();
                else if (c == 3) DeleteEmployee();
                else Console.WriteLine("Invalid choice");

                Console.Write("\nDo you want to continue? (y/n): ");
                choice = Console.ReadLine();
            }
        }

        static void GetEmployees()
        {
            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                con.Open();
                string query = @"
                    SELECT e.EmployeeID, e.Name, e.ReportingManager, e.EmployeeType,
                           p.JoiningDate, p.ExperienceYears, p.BasicSalary, p.DA, p.HRA, p.PF, p.NetSalary,
                           c.ContractDate, c.DurationMonths, c.Charges
                    FROM Employees1 e
                    LEFT JOIN PayrollEmployees1 p ON e.EmployeeID = p.EmployeeID
                    LEFT JOIN ContractEmployees1 c ON e.EmployeeID = c.EmployeeID
                    ORDER BY e.EmployeeID";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                int count = 0;

                Console.WriteLine("\nID\tName\tManager\tType\tDetails");

                while (reader.Read())
                {
                    Console.Write($"{reader["EmployeeID"]}\t{reader["Name"]}\t{reader["ReportingManager"]}\t{reader["EmployeeType"]}");

                    if (reader["EmployeeType"].ToString().ToLower() == "payroll")
                    {
                        Console.WriteLine($"\tJoin:{reader["JoiningDate"]} Exp:{reader["ExperienceYears"]}yrs Net:{reader["NetSalary"]}");
                    }
                    else
                    {
                        Console.WriteLine($"\tContract:{reader["ContractDate"]} Duration:{reader["DurationMonths"]}m Charges:{reader["Charges"]}");
                    }

                    count++;
                }

                Console.WriteLine($"\nTotal Employees: {count}");
            }
        }

        static void AddEmployee()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Manager: ");
            string manager = Console.ReadLine();

            Console.Write("Type (Contract/Payroll): ");
            string type = Console.ReadLine();

            int empId;

            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Employees1 (Name, ReportingManager, EmployeeType) " +
                    "OUTPUT INSERTED.EmployeeID VALUES (@n, @m, @t)", con);

                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@m", manager);
                cmd.Parameters.AddWithValue("@t", type);

                empId = (int)cmd.ExecuteScalar();

                if (type.ToLower() == "contract")
                {
                    Console.Write("Contract Date (yyyy-mm-dd): ");
                    string date = Console.ReadLine();
                    Console.Write("Duration (months): ");
                    int dur = int.Parse(Console.ReadLine());
                    Console.Write("Charges: ");
                    decimal charges = decimal.Parse(Console.ReadLine());

                    SqlCommand cCmd = new SqlCommand(
                        "INSERT INTO ContractEmployees1 VALUES (@id, @date, @dur, @charges)", con);
                    cCmd.Parameters.AddWithValue("@id", empId);
                    cCmd.Parameters.AddWithValue("@date", date);
                    cCmd.Parameters.AddWithValue("@dur", dur);
                    cCmd.Parameters.AddWithValue("@charges", charges);
                    cCmd.ExecuteNonQuery();
                }
                else if (type.ToLower() == "payroll")
                {
                    Console.Write("Joining Date (yyyy-mm-dd): ");
                    string date = Console.ReadLine();
                    Console.Write("Experience (years): ");
                    int exp = int.Parse(Console.ReadLine());
                    Console.Write("Basic Salary: ");
                    decimal basic = decimal.Parse(Console.ReadLine());

                    decimal da, hra, pf;
                    if (exp > 10) { da = basic * 0.10m; hra = basic * 0.085m; pf = 6200; }
                    else if (exp > 7) { da = basic * 0.07m; hra = basic * 0.065m; pf = 4100; }
                    else if (exp > 5) { da = basic * 0.041m; hra = basic * 0.038m; pf = 1800; }
                    else { da = basic * 0.019m; hra = basic * 0.02m; pf = 1200; }

                    decimal net = basic + da + hra - pf;

                    SqlCommand pCmd = new SqlCommand(
                        "INSERT INTO PayrollEmployees1 VALUES (@id, @date, @exp, @basic, @da, @hra, @pf, @net)", con);
                    pCmd.Parameters.AddWithValue("@id", empId);
                    pCmd.Parameters.AddWithValue("@date", date);
                    pCmd.Parameters.AddWithValue("@exp", exp);
                    pCmd.Parameters.AddWithValue("@basic", basic);
                    pCmd.Parameters.AddWithValue("@da", da);
                    pCmd.Parameters.AddWithValue("@hra", hra);
                    pCmd.Parameters.AddWithValue("@pf", pf);
                    pCmd.Parameters.AddWithValue("@net", net);
                    pCmd.ExecuteNonQuery();
                }
            }
            Console.WriteLine("Employee Added Successfully!");
        }

        static void DeleteEmployee()
        {
            Console.Write("Enter Employee ID to delete: ");
            int id = int.Parse(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(GetConnectionString()))
            {
                con.Open();

                SqlCommand d1 = new SqlCommand("DELETE FROM ContractEmployees1 WHERE EmployeeID=@id", con);
                d1.Parameters.AddWithValue("@id", id);
                d1.ExecuteNonQuery();

                SqlCommand d2 = new SqlCommand("DELETE FROM PayrollEmployees1 WHERE EmployeeID=@id", con);
                d2.Parameters.AddWithValue("@id", id);
                d2.ExecuteNonQuery();

                SqlCommand d3 = new SqlCommand("DELETE FROM Employees1 WHERE EmployeeID=@id", con);
                d3.Parameters.AddWithValue("@id", id);
                int rows = d3.ExecuteNonQuery();

                Console.WriteLine(rows > 0 ? "Employee Deleted" : "No Employee Found");
            }
        }
    }
}
