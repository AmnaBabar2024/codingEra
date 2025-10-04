namespace FoodDelivery.Models
{
    public class Cart
    {
        public int CartId { get; set; }
        public int UserId {  get; set; }
        public int ItemId {  get; set; }
        public int Quantity { get; set; }
    }
    // cart_id, user_id, item_id, quantity.
}
