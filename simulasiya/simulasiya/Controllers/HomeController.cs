using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using simulasiya.Services.Interfaces;
namespace simulasiya.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWorkerService _workerService;
        public HomeController(IWorkerService workerService)
        {
            _workerService = workerService;
            
        }

        public async Task<IActionResult> Index()
        {
            var data = await _workerService.GetAllAsync();


            return View(data);
        }

    
        
    }
}
