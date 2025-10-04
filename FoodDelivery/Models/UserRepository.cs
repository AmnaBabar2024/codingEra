using Microsoft.AspNetCore.Identity;
using FoodDelivery.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
namespace FoodDelivery.Models
{
    public class UserRepository
    {
        public void AddUser(User user)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "insert into [User](Username,Password,BillingAddress,PhoneNumber) values(@n,@p,@bAd,@phn)";
                SqlParameter sqlP1 = new SqlParameter("n", user.Username);
                SqlParameter sqlP2 = new SqlParameter("p", user.Password);
                SqlParameter sqlP3 = new SqlParameter("bAd", user.BillingAddress);
                SqlParameter sqlP4 = new SqlParameter("phn", user.PhoneNumber);
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.Add(sqlP1);
                cmd.Parameters.Add(sqlP2);
                cmd.Parameters.Add(sqlP3);
                cmd.Parameters.Add(sqlP4);
                connection.Open();
                int count = cmd.ExecuteNonQuery();
                Console.WriteLine($"Number of rows affected:{count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reported: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

        }
        public User GetUserById(int userId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            User user = new User();
            try
            {
                string query = "Select * from [User] where UserId = @id";
                SqlParameter sqlParameter = new SqlParameter("id", userId);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    user.UserId = reader.GetInt32(0);
                    user.Username = reader.GetString(1);
                    user.Password = reader.GetString(2);
                    user.BillingAddress = reader.GetString(3);
                    user.PhoneNumber = reader.GetString(4);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error reported: " + e.Message);
            }
            finally
            {
                conn.Close();
            }
            return user;
        }
        public User GetUserByUsername(string username)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            User user = new User();
            try
            {
                string query = "Select * from [User] where Username = @name";
                SqlParameter sqlParameter = new SqlParameter("name", username);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    user.UserId = reader.GetInt32(0);
                    user.Username = reader.GetString(1);
                    user.Password = reader.GetString(2);
                    user.BillingAddress = reader.GetString(3);
                    user.PhoneNumber = reader.GetString(4);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error reported: " + e.Message);
            }
            finally
            {
                conn.Close();
            }
            return user;
        }
        public void UpdateUser(User user)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = $"Update [User] set Username =@n,Password =@p,BillingAddress =@bAd,PhoneNumber =@phn where UserId = @uId";
                SqlParameter sqlP1 = new SqlParameter("n", user.Username);
                SqlParameter sqlP2 = new SqlParameter("p", user.Password);
                SqlParameter sqlP3 = new SqlParameter("bAd", user.BillingAddress);
                SqlParameter sqlP4 = new SqlParameter("phn", user.PhoneNumber);
                SqlParameter sqlP5 = new SqlParameter("uId", user.UserId);
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.Add(sqlP1);
                cmd.Parameters.Add(sqlP2);
                cmd.Parameters.Add(sqlP3);
                cmd.Parameters.Add(sqlP4);
                cmd.Parameters.Add(sqlP5);
                connection.Open();
                int count = cmd.ExecuteNonQuery();
                Console.WriteLine($"Number of rows affected:{count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reported: " + ex.Message);
            }
            finally
            {
                connection.Close();
            }

        }
        public void DeleteUser(int userId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            try
            {
                string query = "Delete from [User] where UserId = @id";
                SqlParameter sqlParameter = new SqlParameter("id", userId);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                int count = cmd.ExecuteNonQuery();
                Console.WriteLine($"Number of rows affected:{count}");

            }
            catch (Exception e)
            {
                Console.WriteLine("Error reported: " + e.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public List<User> GetAllUsers()
        {
            List<User> userList = new List<User>();
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            try
            {
                string query = "Select * from [User]";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    User user = new User();
                    user.UserId = reader.GetInt32(0);
                    user.Username = reader.GetString(1);
                    user.Password = reader.GetString(2);
                    user.BillingAddress = reader.GetString(3);
                    user.PhoneNumber = reader.GetString(4);
                    userList.Add(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reported: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return userList;

        }
    }
}
