using Microsoft.AspNetCore.Mvc;
using Infrastructure;
using Training_Section.Models;
using Core;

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

            Interactive_Details currentDetail = await _trainingRepository.GetDetailByStepAsync(training.ID, currentStep);

            // Если currentDetail равен null, создаем новую пустую деталь
            if (currentDetail == null)
            {
                currentDetail = new Interactive_Details
                {
                    Image = "", // Пустая картинка
                    Text = $"Шаг {currentStep}" // Сообщение по умолчанию
                };
            }

            var parameters = currentDetail != null
                ? await _trainingRepository.GetParametersByDetailId(currentDetail.ID)
                : Enumerable.Empty<Parameters>();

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
