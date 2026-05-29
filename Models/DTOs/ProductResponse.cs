namespace final_dart.Models.DTOs
{
    public class ProductResponse
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Stock { get; set; }
        public double Qty { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
    }
}