using simulasiya.Models;
using System.ComponentModel.DataAnnotations;

namespace simulasiya.ViewModels.Worker
{
    public class WorkerUIVM
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
