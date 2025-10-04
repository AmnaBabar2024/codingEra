namespace FoodDelivery.Models
{
    public class Reservation
    {
        public int ResrvId { get; set; }
        public int UserId {  get; set; }
        public DateOnly Date {  get; set; }
        public TimeOnly Time { get; set; }
        public int GuestCount {  get; set; }
    }
}
