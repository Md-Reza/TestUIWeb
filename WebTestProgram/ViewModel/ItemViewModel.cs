namespace WebTestProgram.ViewModel
{
    public class ItemViewModel
    {
        public long ItemID { get; set; }
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal Discount { get; set; }
        public bool Inactive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }
}
