using Microsoft.AspNetCore.Mvc;
using Infrastructure;
using Core;
using System.Threading.Tasks;

namespace TrainingSection.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ITrainingRepository _trainingRepository;

        public AdminController(ITrainingRepository trainingRepository)
        {
            _trainingRepository = trainingRepository;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["CurrentController"] = "Admin";
            var trainings = await _trainingRepository.GetAllTrainingsAsync();
            return View(trainings);
        }

        // Создание нового обучения через AJAX
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Training training)
        {
            if (ModelState.IsValid)
            {
                await _trainingRepository.AddTrainingAsync(training);
                return Ok(); // Возвращает статус 200
            }
            return BadRequest(ModelState); // Возвращает статус 400 с ошибками валидации
        }

        // Редактирование существующего обучения через AJAX
        [HttpPost]
        public async Task<IActionResult> Edit([FromBody] Training training)
        {
            if (ModelState.IsValid)
            {
                await _trainingRepository.UpdateTrainingAsync(training);
                return Ok(); // Возвращает статус 200
            }
            return BadRequest(ModelState); // Возвращает статус 400 с ошибками валидации
        }

        // Удаление обучения
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _trainingRepository.DeleteTrainingAsync(id);
            return Ok(); // Возвращает статус 200
        }


        [HttpPost]
        public async Task<IActionResult> UploadImage(int trainingId, int currentStep, IFormFile image)
        {
            if (image != null && image.Length > 0)
            {
                // Сохранение нового изображения в файловой системе
                var fileName = Path.GetFileName(image.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(stream);
                }

                // Проверка на существование записи для текущего шага
                var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);

                if (existingDetail != null)
                {
                    // Обновляем существующую запись
                    existingDetail.Image = $"/image/{fileName}";
                    existingDetail.Text = $"Описание изображения для шага {currentStep}"; // Обновите текст, если нужно

                    await _trainingRepository.UpdateInteractiveDetailAsync(existingDetail); // Обновите метод в репозитории
                }
                else
                {
                    // Создание нового объекта Interactive_Details
                    var newDetail = new Interactive_Details
                    {
                        ID_Training = trainingId,
                        Step = currentStep,
                        Image = $"/image/{fileName}",
                        Text = $"Описание изображения для шага {currentStep}"
                    };

                    await _trainingRepository.AddInteractiveDetailAsync(newDetail);
                }

                return Json(new { imagePath = $"/image/{fileName}" });
            }

            return BadRequest("Изображение не загружено.");
        }




        [HttpGet]
        public async Task<IActionResult> GetDetailByStep(int trainingId, int step)
        {
            var detail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
            if (detail != null)
            {
                return Json(new
                {
                    image = detail.Image,
                    text = detail.Text
                });
            }
            return Json(new { image = "", text = "" }); // Вернуть пустую строку, если детали не найдены
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteStep(int trainingId, int detailId)
        {
            await _trainingRepository.DeleteInteractiveDetailAsync(detailId); // Удаляем по ID
            return Ok(); // Возвращаем успешный ответ
        }

        //[HttpPost]
        //public async Task<IActionResult> UploadImage(IFormFile image)
        //{
        //    if (image != null && image.Length > 0)
        //    {
        //        // Определяем путь для сохранения
        //        var fileName = Path.GetFileName(image.FileName);
        //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);

        //        // Сохраняем изображение на сервере
        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await image.CopyToAsync(stream);
        //        }

        //        // Добавляем информацию об изображении в базу данных
        //        var newImage = new Images
        //        {
        //            Image = $"/image/{fileName}", // Сохраняем путь к изображению
        //            Text = "Описание изображения" // Здесь можете добавить нужное описание
        //        };

        //        await _trainingRepository.AddImageAsync(newImage);

        //        return Json(new { imagePath = newImage.Image });
        //    }

        //    return BadRequest("Изображение не загружено.");
        //}
    }
}
