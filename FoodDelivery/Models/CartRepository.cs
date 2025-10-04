using Microsoft.Data.SqlClient;

namespace FoodDelivery.Models
{
    public class CartRepository
    {
        public void AddToCart(Cart cart)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "insert into Cart(UserId,ItemId,Quantity) values(@uid,@item,@qnt)";
                SqlParameter sqlP1 = new SqlParameter("uid", cart.UserId);
                SqlParameter sqlP2 = new SqlParameter("item", cart.ItemId);
                SqlParameter sqlP3 = new SqlParameter("qnt", cart.Quantity);
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.Add(sqlP1);
                cmd.Parameters.Add(sqlP2);
                cmd.Parameters.Add(sqlP3); 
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
        
        public void UpdateCart(Cart cart)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "Update Cart set UserId = @id,ItemId = @item,Quantity = @qnt where CartId = @cid";
                SqlParameter sqlP1 = new SqlParameter("cid", cart.CartId);
                SqlParameter sqlP2 = new SqlParameter("uid", cart.UserId);
                SqlParameter sqlP3 = new SqlParameter("item", cart.ItemId);
                SqlParameter sqlP4 = new SqlParameter("qnt", cart.Quantity);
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
        public Cart ViewCart(int cartId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            Cart cart = new Cart();
            try
            {
                string query = "Select * from Cart where CartId = @id";
                SqlParameter sqlParameter = new SqlParameter("id", cartId);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cart.CartId = reader.GetInt32(0);
                    cart.UserId = reader.GetInt32(1);
                    cart.ItemId = reader.GetInt32(2);
                    cart.Quantity = reader.GetInt32(3);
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
            return cart;
        }
        public List<Cart> GetCartsByUserId(int userId)
        {
            List<Cart> carts = new List<Cart>();

            using (SqlConnection connection = new SqlConnection("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True"))
            {
                string query = "SELECT * FROM Carts WHERE UserId = @UserId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", userId);

                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    carts.Add(new Cart
                    {
                        CartId = Convert.ToInt32(reader["CartId"]),
                        UserId = Convert.ToInt32(reader["UserId"]),
                        ItemId = Convert.ToInt32(reader["ItemId"]),
                        Quantity = Convert.ToInt32(reader["Quantity"])
                    });
                }
            }

            return carts;
        }
    }
}
