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

            // Извлекаем имя изображения
            var imageName = Path.GetFileName(currentDetail.Image);

            var viewModel = new InteractiveDetailsViewModel
            {
                Training = training,
                Details = interactiveDetails,
                CurrentStep = currentStep,
                CurrentDetail = currentDetail,
                Parameters = parameters, // Добавляем параметры в модель представления
                CurrentImageName = imageName // Передаем имя изображения в модель
            };

            ViewData["CurrentTrainingName"] = training.TrainingName;

            return View(viewModel);
        }

        // Добавляем метод HexToRgb
        private (int r, int g, int b) HexToRgb(string hex)
        {
            hex = hex.Replace("#", "");
            int r = 0, g = 0, b = 0;

            if (hex.Length == 6)
            {
                r = Convert.ToInt32(hex.Substring(0, 2), 16);
                g = Convert.ToInt32(hex.Substring(2, 2), 16);
                b = Convert.ToInt32(hex.Substring(4, 2), 16);
            }
            else if (hex.Length == 3)
            {
                r = Convert.ToInt32(hex[0].ToString() + hex[0].ToString(), 16);
                g = Convert.ToInt32(hex[1].ToString() + hex[1].ToString(), 16);
                b = Convert.ToInt32(hex[2].ToString() + hex[2].ToString(), 16);
            }

            return (r, g, b);
        }





    }
}
