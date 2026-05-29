using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // <-- Need this namespace for DatabaseGenerated

namespace final_dart.Models.Domain
{
    public class Product
    {
        [Key] // Marks it as the Primary Key
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Forces SQL Server to Auto-Increment (1, 2, 3...)
        public int Id { get; set; }

        public string ProductName { get; set; } = string.Empty;
        public int Stock { get; set; }
        public double Qty { get; set; }
        public string ProductDescription { get; set; } = string.Empty;
    }
}