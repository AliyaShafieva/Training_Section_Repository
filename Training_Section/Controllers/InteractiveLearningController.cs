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
            var trainings = (await _trainingRepository.GetAllTrainingsAsync()).ToList();

            foreach (var training in trainings)
            {
                // 1. Ищем первый шаг для каждого обучения
                var firstDetail = await _trainingRepository.GetDetailByStepAsync(training.ID, 1);

                if (firstDetail != null)
                {
                    // 2. Ищем связь InteractiveDetails для этого шага
                    var interactive = await _trainingRepository.GetInteractiveDetailsByStepAsync(firstDetail.ID);

                    if (interactive != null && interactive.ID_Image > 0)
                    {
                        // 3. Получаем саму картинку
                        var image = await _trainingRepository.GetImageByIdAsync(interactive.ID_Image);
                        training.FirstStepImageUrl = image?.NameImage ?? "/image/default-preview.png";
                    }
                    else
                    {
                        training.FirstStepImageUrl = "/image/default-preview.png";
                    }
                }
                else
                {
                    training.FirstStepImageUrl = "/image/default-preview.png";
                }
            }
            return View(trainings);
        }

        public async Task<IActionResult> InteractiveDetails(int id, int? step)
        {
            var training = await _trainingRepository.GetTrainingByIdAsync(id);
            if (training == null) return NotFound();

            var detailsList = await _trainingRepository.GetStepTrainingByTrainingIdAsync(id);
            var currentStep = step ?? 1;

            var stepDetail = detailsList.FirstOrDefault(d => d.Step == currentStep);
            if (stepDetail == null)
            {
                stepDetail = new StepTraining { ID_Training = training.ID, Step = currentStep };
                await _trainingRepository.AddStepTrainingAsync(stepDetail);
                stepDetail = await _trainingRepository.GetDetailByStepAsync(training.ID, currentStep);
            }
            // 1. ПОЛУЧАЕМ ВСЕ СВЯЗИ ДЛЯ ШАГА
            var allInteractiveDetails = await _trainingRepository.GetAllInteractiveDetailsByStepIdAsync(stepDetail.ID);

            // 2. ЗАГРУЖАЕМ ВСЕ КАРТИНКИ ДЛЯ ЭТИХ СВЯЗЕЙ
            var imageList = new List<Image>();
            foreach (var d in allInteractiveDetails)
            {
                var img = await _trainingRepository.GetImageByIdAsync(d.ID_Image);
                if (img != null) imageList.Add(img);
            }
            // 3. ПОЛУЧАЕМ ОСНОВНУЮ КАРТИНКУ (для текущего предпросмотра)
            var interactiveDetails = await _trainingRepository.GetInteractiveDetailsByStepAsync(stepDetail.ID);
            Image image = null;
            if (interactiveDetails != null && interactiveDetails.ID_Image > 0)
            {
                image = await _trainingRepository.GetImageByIdAsync(interactiveDetails.ID_Image);
            }
            // 4. ПОЛУЧАЕМ ПАРАМЕТРЫ
            var parameters = await _trainingRepository.GetParametersByDetailId(stepDetail.ID);
            // 5. СОБИРАЕМ VIEWMODEL
            var viewModel = new InteractiveDetailsViewModel
            {
                Training = training,
                Details = detailsList,
                CurrentStep = currentStep,
                CurrentStepDetail = stepDetail,
                InteractiveDetails = interactiveDetails ?? new InteractiveDetails(),
                CurrentImage = image ?? new Image { NameImage = "/image/default-preview.png" },
                Parameters = parameters,
                AllAvailableImages = imageList // !!! ТЕПЕРЬ ВСЕ КАРТИНКИ ПОПАДАЮТ В ПРЕДСТАВЛЕНИЕ !!!
            };
            ViewData["CurrentTrainingName"] = training.TrainingName;
            return View(viewModel);
        }
        //var training = await _trainingRepository.GetTrainingByIdAsync(id);
        //if (training == null)
        //{
        //    return NotFound();
        //}

        //var interactiveDetails = await _trainingRepository.GetInteractiveDetailsByTrainingIdAsync(training.ID);



        //var currentStep = step ?? 1; // Если step не задан, используем 1 как значение по умолчанию

        //Interactive_Details currentDetail = await _trainingRepository.GetDetailByStepAsync(training.ID, currentStep);

        //// Если currentDetail равен null, создаем новую пустую деталь
        //if (currentDetail == null)
        //{
        //    currentDetail = new Interactive_Details
        //    {
        //        Image = "", // Пустая картинка
        //        //Text = $"Шаг {currentStep}" // Сообщение по умолчанию
        //    };
        //}

        //var parameters = currentDetail != null
        //    ? await _trainingRepository.GetParametersByDetailId(currentDetail.ID)
        //    : Enumerable.Empty<Parameters>();

        //// Извлекаем имя изображения
        //var imageName = Path.GetFileName(currentDetail.Image);

        //var viewModel = new InteractiveDetailsViewModel
        //{
        //    Training = training,
        //    Details = interactiveDetails,
        //    CurrentStep = currentStep,
        //    CurrentDetail = currentDetail,
        //    Parameters = parameters, // Добавляем параметры в модель представления
        //    CurrentImageName = imageName // Передаем имя изображения в модель
        //};

        //ViewData["CurrentTrainingName"] = training.TrainingName;

        //return View(viewModel);

        [HttpGet]
        public async Task<IActionResult> GetImageByResolution(int stepId, string resolution)
        {
            var details = await _trainingRepository.GetInteractiveDetailsByStepAndResAsync(stepId, resolution);
            if (details != null && details.ID_Image > 0)
            {
                var image = await _trainingRepository.GetImageByIdAsync(details.ID_Image);
                return Json(new { path = image.NameImage });
            }
            return Json(new { path = "/image/default-preview.png" });
        }

    }
}
