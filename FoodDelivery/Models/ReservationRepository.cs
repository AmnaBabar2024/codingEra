using Microsoft.Data.SqlClient;

namespace FoodDelivery.Models
{
    public class ReservationRepository
    {
        public void CreateReservation(Reservation resrv)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "insert into Reservations(UserId,Date,Time,GuestCount) output inserted.ResrvId values(@uid,@d,@t,@g_cnt)";
                SqlParameter sqlP1 = new SqlParameter("uid", resrv.UserId);
                SqlParameter sqlP2 = new SqlParameter("d", resrv.Date);
                SqlParameter sqlP3 = new SqlParameter("t", resrv.Time);
                SqlParameter sqlP4 = new SqlParameter("g_cnt", resrv.GuestCount);
                SqlCommand cmd = new SqlCommand(query, connection);

                cmd.Parameters.Add(sqlP1);
                cmd.Parameters.Add(sqlP2);
                cmd.Parameters.Add(sqlP3);
                cmd.Parameters.Add(sqlP4);
                connection.Open();
                resrv.ResrvId = (int)cmd.ExecuteScalar();
                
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
        public void UpdateReservation(Reservation resrv)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "Update Reservations set UserId = @uid,Date = @d,Time = @t,GuestCount =@g_cnt where ResrvId=@rid";
                SqlParameter sqlP1 = new SqlParameter("uid", resrv.UserId);
                SqlParameter sqlP2 = new SqlParameter("d", resrv.Date);
                SqlParameter sqlP3 = new SqlParameter("t", resrv.Time);
                SqlParameter sqlP4 = new SqlParameter("g_cnt", resrv.GuestCount);
                SqlParameter sqlP5 = new SqlParameter("rid", resrv.ResrvId);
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
        public void CancelReservation(int resrvId)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Food_Delivery_Dine-In;Integrated Security=True";
            SqlConnection connection = new SqlConnection(connStr);
            try
            {
                string query = "Delete from Reservations where ResrvId = @rid";
                SqlParameter sqlP = new SqlParameter("rid", resrvId);
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.Add(sqlP);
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
    }
}
