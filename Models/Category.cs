using System.ComponentModel.DataAnnotations;

namespace Lap_07.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên loại không được để trống")]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}