using MySql.Data.MySqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Mysqlx.Expect.Open.Types.Condition.Types;

namespace Week7COM25A1
{
    internal class Cat : Animal
    {
        public Cat(string name, int age) : base(name, age)
        {
        }

        public override void MakeSound()
        {
            Console.WriteLine("Enter Product Name");
            string productName = Console.ReadLine();
            Console.WriteLine("Enter Quantity");
            int quantity = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter Price");
            int price = int.Parse(Console.ReadLine());
            string Connectionstring = "Server=localhost;Database=supermarketdb;User Id=root;Password=admin123;";
            using (MySqlConnection conn = new MySqlConnection(Connectionstring))
            {
                try
                {
                    conn.Open();
                    string sql = "INSERT INTO Products (product_name, price,stock) VALUES (@product_name, @price,@stock)";


                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                      
                        cmd.Parameters.AddWithValue("@product_name", productName);
                        cmd.Parameters.AddWithValue("@price", quantity);
                        cmd.Parameters.AddWithValue("@stock", price);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        Console.WriteLine($"{rowsAffected} row(s) inserted.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }

        }
    }
}
