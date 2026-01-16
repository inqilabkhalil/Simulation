using System.ComponentModel.DataAnnotations;

namespace simulasiya.Models
{
    public class Category : BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public ICollection<Worker> Workers { get; set; }
    }
}
