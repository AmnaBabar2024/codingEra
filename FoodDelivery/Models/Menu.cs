namespace FoodDelivery.Models
{
    public class Menu
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string Description {  get; set; }
        public double Price {  get; set; }
        public string Availability { get; set; }
        public string ImageUrl { get; set; }

    }
}

