namespace MyFinalMVCProject.Models
{
    public class Stationery
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Brand { get; set; }
        public decimal Price { get; set; }

        public int SupplierId { get; set; }
        public Supplier? Supplier { get; set; }
    }
}
