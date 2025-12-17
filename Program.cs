using Microsoft.Data.SqlClient;
using System.Data;
namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection("Server=ONOFF-PC\\SQLEXPRESS01;Database=AdoNetIntroHmTsk;Trusted_connection=true;TrustServerCertificate=true");
            connection.Open();

            start:
            Console.WriteLine("Hello! Welcome to PizzaMizza!");
            Console.WriteLine("1. See all pizzas");
            Console.WriteLine("2. Add new pizza");
            Console.WriteLine("3. Delete certain pizza");
            Console.WriteLine("4. Quit");
            
            string input = Console.ReadLine();
            Console.Clear();

            switch (input)
            {
                case "1":
                    PrintAllPizzas(connection);
                    break;
                case "2":
nameInput:
                    Console.WriteLine("Write the name of a new pizza: ");
                    string name = Console.ReadLine();

                    if (name == null || name.Length < 3)
                    {
                        Console.WriteLine("Wrong input. Try again please!");
                        goto nameInput;
                    }
priceInput:
                    Console.WriteLine("Write price: ");
                    string priceInput = Console.ReadLine();

                    var isParsed = decimal.TryParse(priceInput, out decimal price);
                    if (!isParsed)
                    {
                        Console.WriteLine("Wrong input. Try again please!");
                        goto priceInput;
                    }



ingramInput:
                    Console.WriteLine("Write ingridient count: ");
                    string ingramInput = Console.ReadLine();

                    var isItParsed = decimal.TryParse(ingramInput, out decimal ingridientamount);
                    if (!isItParsed)
                    {
                        Console.WriteLine("Wrong input. Try again please!");
                        goto ingramInput;
                    }


                    SqlCommand insertCommand = new SqlCommand($"insert into Pizzas (Name, Price, IngredientCount)\r\nvalues \r\n('{name}', {price}, {ingridientamount})", connection);

                    var insertResult = insertCommand.ExecuteNonQuery();
                    if (insertResult > 0) Console.WriteLine("Pizza added successfully");
                    break;
                case "3":
                    PrintAllPizzas(connection);
IdInput:
                    Console.WriteLine("Enter ID of the pizza you want to delete"); 
                    string Idinput = Console.ReadLine(); 
                    var idIsParsed = int.TryParse(Idinput, out int id);
                    if (!idIsParsed)
                    {
                        Console.WriteLine("Wrong input. Try again please!");
                        goto IdInput;
                    }
                    SqlCommand deleteCommand = new SqlCommand($"DELETE FROM Products Where Id={id}", connection);
                    var deleteResult = deleteCommand.ExecuteNonQuery();
                    if (deleteResult == 0)
                    {
                        Console.WriteLine("Did found ID");
                    }
                    else
                    {
                        Console.WriteLine("Pizza deleted successfully");
                    }
                        break;
                case "4":
                    break;
            }
            Console.WriteLine();
            goto start;

             
        }

        private static void PrintAllPizzas(SqlConnection connection)
        {
            SqlCommand getAllCommand = new SqlCommand("SELECT * FROM Pizzas", connection);

            SqlDataAdapter getAllAdapter = new(getAllCommand);
            DataSet getAllDataSet = new();

            getAllAdapter.Fill(getAllDataSet);

            foreach (DataRow row in getAllDataSet.Tables[0].Rows)
            {
                Console.WriteLine($"{row["Id"]}. {row["Name"]}  {row["Price"]}$  {row["IngredientCount"]}");
            }
        }
    }
}
