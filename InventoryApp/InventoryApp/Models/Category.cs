using System.ComponentModel.DataAnnotations;

namespace InventoryApp.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(50)]
        [Display(Name = "Category Name")]
        public string Name { get; set; }

        public ICollection<Product>? Products { get; set; }
    }
}
