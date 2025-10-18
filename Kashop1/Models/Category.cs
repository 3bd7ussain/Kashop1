using System.ComponentModel.DataAnnotations;

namespace Kashop1.Models
{
    public class Category
    {
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(10)]
        public string Name { get; set; } 

        List<Product> Products { get; set; } = new List<Product>();
    }
}
