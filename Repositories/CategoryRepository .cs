using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repositories
{

    public class CategoryRepository
    {

        private readonly string connString;

        public CategoryRepository()
        {
            IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<DifficulltyRepository>()
            .Build();

            connString = config["AmazonSQL"];
            //connString = "Server=63.35.214.23,1433;Database=p1;User Id=sa;Password=@Pizza123;TrustServerCertificate=True;";
       }

        public List<Category> GetDifficulties()
        {
            List<Category> difficulties = new List<Category>();

            SqlConnection sqlConnection = new SqlConnection(connString);
            SqlCommand sqlCommand = new SqlCommand("SELECT ID, category FROM Categories", sqlConnection);

            sqlConnection.Open();

            SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                Category category = new Category
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                };
                difficulties.Add(category);
            }

            sqlConnection.Close();
            return difficulties;
        }

        public void AddCategory(Category category)
        {
            SqlConnection sqlConnection = new SqlConnection(connString);
            SqlCommand sqlCommand = new SqlCommand("Insert into Categories values (@name)", sqlConnection);
            sqlCommand.Parameters.AddWithValue("@name", category.Name);

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }


    }
}
