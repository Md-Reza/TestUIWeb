using System.ComponentModel.DataAnnotations;

namespace WebTestProgram.Dto
{
    public class ItemDto
    {
        public long ItemID { get; set; }
        [Required(ErrorMessage = "Item Name is required")]
        public string Name { get; set; }
        public string CategoryName { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public decimal Discount { get; set; }
        public bool Inactive { get; set; }
    }
}
