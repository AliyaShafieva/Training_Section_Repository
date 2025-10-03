using Microsoft.AspNetCore.Mvc;
using Infrastructure;

namespace TrainingSection.Web.Controllers
{
    public class InteractiveLearningController : Controller
    {
        private readonly ITrainingRepository _trainingRepository;

        public InteractiveLearningController(ITrainingRepository trainingRepository)
        {
            _trainingRepository = trainingRepository;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["CurrentController"] = "InteractiveLearning";
            var trainings = await _trainingRepository.GetAllTrainingsAsync();
            return View(trainings);
        }
    }
}
