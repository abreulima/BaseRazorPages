using Microsoft.Data.SqlClient;
using Models;
using Microsoft.Extensions.Configuration;
using Helpers;

namespace Repositories
{
    public class UserRepository
    {
        readonly string connString;

        public UserRepository()
        {
            IConfigurationRoot config = new ConfigurationBuilder()
            .AddUserSecrets<UserRepository>()
            .Build();

            connString = config["AmazonSQL"];
            //connString = "Server=63.35.214.23,1433;Database=p1;User Id=sa;Password=@Pizza123;TrustServerCertificate=True;";

        }

        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            SqlConnection sqlConnection = new SqlConnection(connString);
            SqlCommand sqlCommand = new SqlCommand("SELECT firstName, password, isAdmin FROM Users", sqlConnection);

            sqlConnection.Open();

            SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                User user = new User();
                user.Name = reader.GetString(0);
                user.Password = reader.GetString(1);
                user.IsAdmin = reader.GetBoolean(2);
                users.Add(user);
            }

            sqlConnection.Close();

            return users;
        }

       public void AddUser(User user)
        {
            SqlConnection sqlConnection = new SqlConnection(connString);
            SqlCommand sqlCommand = new SqlCommand("INSERT INTO Users (firstName, password) VALUES (@name, @password)", sqlConnection);

            string hashedPassword = HashHelper.GenerateHash(user.Password);

            sqlCommand.Parameters.AddWithValue("@name", user.Name);
            sqlCommand.Parameters.AddWithValue("@password", hashedPassword);

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();
            sqlConnection.Close();
        }

    }
}
