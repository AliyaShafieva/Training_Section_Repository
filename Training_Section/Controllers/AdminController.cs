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
    }
}
