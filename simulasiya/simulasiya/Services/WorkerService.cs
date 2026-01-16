using Microsoft.EntityFrameworkCore;
using simulasiya.Data;
using simulasiya.Services.Interfaces;
using simulasiya.ViewModels.Worker;

namespace simulasiya.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly AppDbContext _context;
        public WorkerService(AppDbContext context)
        {
            _context = context;
            
        }
        public async Task<IEnumerable<WorkerUIVM>> GetAllAsync()
        {
            var workers = await _context.Workers.Include(i => i.Category).Select(item => new WorkerUIVM
            {
                Image = item.Image,
                Name = item.Name,
                CategoryName = item.Category.Name,
            }).ToListAsync();
            return workers;


            
        }
    }
}
