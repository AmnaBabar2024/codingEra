using FoodDelivery.Models;
using Microsoft.Data.SqlClient;

namespace FoodDelivery.Models
{
    public class MenuRepository
    {
        public List<Menu> GetMenu()
        {
            List<Menu> menuList = new List<Menu>()
            {
                new Menu { ItemId = 10,ItemName="IceCream",Description="Vanilla IceCream with Chocolate",Price=200.99,Availability="12pm-to-11pm",ImageUrl= "\\images\\icecream.jpg"},
                new Menu { ItemId = 11, ItemName = "Garlic Bread", Description = "Toasted bread with garlic and herbs", Price = 500.90, Availability = "03pm-to-11pm", ImageUrl = "\\images\\garlicBread.jpg"},
                new Menu { ItemId = 12, ItemName = "Pizza", Description = "Pizza with flavor of your choice", Price = 1400.00, Availability = "03pm-to-11pm", ImageUrl = "\\images\\pizza.jpg"},
                new Menu { ItemId = 13, ItemName = "Spaghetti Carbonara", Description = "Pasta with creamy sauce, bacon, and parmesan", Price = 900.00, Availability = "03pm-to-11pm", ImageUrl = "\\images\\welcome.jpg"},
                new Menu { ItemId = 14, ItemName = "Fresh Lemonade", Description = "Freshly squeezed lemonade", Price = 900.00, Availability = "02pm-to-10pm", ImageUrl = "\\images\\fresh_lemonade.jpg"}
            };
            return menuList;
        }
        public Menu SearchItem(string name)
        {
            List<Menu> list = GetMenu();
            return list.FirstOrDefault(m => m.ItemName.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
        public void AddMenuItem(Menu menuItem)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "insert into Menu(ItemId,ItemName,Description,Price,Availability) values(@id,@n,@desc,@pr,@av)";
                SqlParameter sqlP1 = new SqlParameter("id", menuItem.ItemId);
                SqlParameter sqlP2 = new SqlParameter("n", menuItem.ItemName);
                SqlParameter sqlP3 = new SqlParameter("desc", menuItem.Description);
                SqlParameter sqlP4 = new SqlParameter("pr", menuItem.Price);
                SqlParameter sqlP5 = new SqlParameter("av", menuItem.Availability);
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
        public List<Menu>GetMenuItems()
        {
            List <Menu> itemslist = new List<Menu>();        
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            try
            {
                string query = "Select * from Menu";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Menu item = new Menu();
                    item.ItemId = reader.GetInt32(0);
                    item.ItemName = reader.GetString(1);
                    item.Description = reader.GetString(2);
                    item.Price = reader.GetDouble(3);
                    item.Availability = reader.GetString(4);
                    itemslist.Add(item);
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
            return itemslist;
        }
        public Menu GetMenuItemById(int itemId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            Menu item = new Menu();
            try
            {
                string query = "Select * from Menu where ItemId = @id";
                SqlParameter sqlParameter = new SqlParameter("id", itemId);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    item.ItemId = reader.GetInt32(0);
                    item.ItemName = reader.GetString(1);
                    item.Description = reader.GetString(2);
                    item.Price = reader.GetDouble(3);
                    item.Availability = reader.GetString(4);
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
            return item;
        }
        public Menu GetMenuItemByName(string itemName)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            Menu item = new Menu();
            try
            {
                string query = "Select * from Menu where ItemName = @n";
                SqlParameter sqlParameter = new SqlParameter("n", itemName);
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(sqlParameter);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    item.ItemId = reader.GetInt32(0);
                    item.ItemName = reader.GetString(1);
                    item.Description = reader.GetString(2);
                    item.Price = reader.GetDouble(3);
                    item.Availability = reader.GetString(4);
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
            return item;
        }
        public void UpdateMenuItem(Menu item)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            try
            {
                string query = "Update Menu set ItemName =@n,Description =@ds,Price =@prc,Availability=@av where ItemId = @id";
                SqlParameter sqlP1 = new SqlParameter("id", item.ItemId);
                SqlParameter sqlP2 = new SqlParameter("n", item.ItemName);
                SqlParameter sqlP3 = new SqlParameter("ds", item.Description);
                SqlParameter sqlP4 = new SqlParameter("prc", item.Price);
                SqlParameter sqlP5 = new SqlParameter("av", item.Availability);          
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.Add(sqlP1);
                cmd.Parameters.Add(sqlP2);
                cmd.Parameters.Add(sqlP3);
                cmd.Parameters.Add(sqlP4);
                cmd.Parameters.Add(sqlP5);
                conn.Open();
                int count = cmd.ExecuteNonQuery();
                Console.WriteLine($"Number of rows affected:{count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reported: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void DeleteMenuItem(int itemId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connStr);
            try
            {
                string query = "Delete from Menu where ItemId = @id";
                SqlParameter sqlParameter = new SqlParameter("id", itemId);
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
    }
}
