using simulasiya.ViewModels.Worker;

namespace simulasiya.Services.Interfaces
{
    public interface IWorkerService
    {
        Task<IEnumerable<WorkerUIVM>> GetAllAsync();
    }
}
