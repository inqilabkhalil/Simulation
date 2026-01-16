using System.ComponentModel.DataAnnotations;

namespace simulasiya.Models
{
    public class Worker : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public Category Category { get; set; }
        [Required]  
        public int CategoryId { get; set; }
        public string Image { get; set; }

    }
}
