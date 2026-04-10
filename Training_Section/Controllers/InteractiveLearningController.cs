using Microsoft.AspNetCore.Mvc;
using Infrastructure;
using Training_Section.Models;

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

        public async Task<IActionResult> InteractiveDetails(int id, int? step)
        {
            var training = await _trainingRepository.GetTrainingByIdAsync(id);
            if (training == null)
            {
                return NotFound();
            }

            var interactiveDetails = await _trainingRepository.GetInteractiveDetailsByTrainingIdAsync(training.ID);
            var currentStep = step ?? 1; // Если step не задан, используем 1 как значение по умолчанию

            // Получим деталь текущего шага
            var currentDetail = await _trainingRepository.GetDetailByStepAsync(training.ID, currentStep);

            // Получите параметры для текущей детали
            var parameters = await _trainingRepository.GetParametersByDetailId(currentDetail.ID_EParameters);

            var viewModel = new InteractiveDetailsViewModel
            {
                Training = training,
                Details = interactiveDetails,
                CurrentStep = currentStep,
                CurrentDetail = currentDetail,
                Parameters = parameters // Добавляем параметры в модель представления
            };

            return View(viewModel);
        }
        //public async Task<IActionResult> InteractiveDetails(int id)
        //{
        //    var training = await _trainingRepository.GetTrainingByIdAsync(id);
        //    if (training == null)
        //    {
        //        return NotFound();
        //    }

        //    var interactiveDetails = await _trainingRepository.GetInteractiveDetailsByTrainingIdAsync(training.ID);

        //    var viewModel = new InteractiveDetailsViewModel
        //    {
        //        Training = training,      // Забираем напрямую, так как training - это один объект
        //        Details = interactiveDetails
        //    };


        //    return View(viewModel);
        //}



    }
}
