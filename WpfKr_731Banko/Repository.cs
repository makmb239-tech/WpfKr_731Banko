using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using MySql.Data.MySqlClient;
namespace WpfKr_731Banko
{
    
    class Repository
    {
        // Метод для отримання списку асортименту з бази даних
        public List<Assortment> repo()
        {
            var assortmentList = new List<Assortment>();
            string connectionString = "Server=localhost;Database=pharmacyassortment;Uid=root;Pwd=;";

            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM assortment";

                using (var command = new MySqlCommand(query, connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string name = reader.GetString("Name");
                            string company = reader.GetString("Company");
                            decimal price = reader.GetDecimal("Price");
                            int quantity = reader.GetInt32("Quantity");
                            Assortment assortmentItem = new Assortment(name, company, price, quantity);
                            assortmentList.Add(assortmentItem);
                        }
                    }
                }
            }

            return assortmentList;
        }
        // Метод для додавання нового асортименту до бази даних
        public void AddAssortment(Assortment assortment)
        {
            string connectionString = "Server=localhost;Database=pharmacyassortment;Uid=root;Pwd=;";
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO assortment (Name, Company, Price, Quantity) VALUES (@Name, @Company, @Price, @Quantity)";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", assortment.Name);
                    command.Parameters.AddWithValue("@Company", assortment.Company);
                    command.Parameters.AddWithValue("@Price", assortment.Price);
                    command.Parameters.AddWithValue("@Quantity", assortment.Quantity);
                    command.ExecuteNonQuery();
                }
            }
        }
        // Метод для видалення асортименту з бази даних за назвою
        public void DeleteAssortment(string name)
        {
            string connectionString = "Server=localhost;Database=pharmacyassortment;Uid=root;Pwd=;";
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM assortment WHERE Name = @Name";
                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", name);
                    command.ExecuteNonQuery();
                }
            }
        }
        public void UpdateAssortment(Assortment oldAssortment, Assortment updatedAssortment)
        {
            string connectionString = "Server=localhost;Database=pharmacyassortment;Uid=root;Pwd=;";
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "UPDATE assortment SET Name = @NewName, Company = @Company, Price = @Price, Quantity = @Quantity WHERE Name = @OldName";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NewName", updatedAssortment.Name);
                    command.Parameters.AddWithValue("@Company", updatedAssortment.Company);
                    command.Parameters.AddWithValue("@Price", updatedAssortment.Price);
                    command.Parameters.AddWithValue("@Quantity", updatedAssortment.Quantity);
                    command.Parameters.AddWithValue("@OldName", oldAssortment.Name);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
    
}
    


    

