namespace WebApp.Models
{
    public class Purchase
    {
        //ID of purchase
        public int PurchaseID { get; set; }

        //Name of the buyer
        public string PurchaseName { get; set; }

        //Location of the buyer
        public string Address { get; set; }

        //ID of book
        public int BookId { get; set; }

        //Day of the purchase
        public DateTime Date { get; set; }
    }
}
