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

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Training training)
        {
            if (ModelState.IsValid)
            {
                await _trainingRepository.AddTrainingAsync(training);
                return RedirectToAction("Index");
            }
            return View(training);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var training = await _trainingRepository.GetTrainingByIdAsync(id);
            if (training == null) return NotFound();
            return View(training);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Training training)
        {
            if (ModelState.IsValid)
            {
                await _trainingRepository.UpdateTrainingAsync(training);
                return RedirectToAction("Index");
            }
            return View(training);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var training = await _trainingRepository.GetTrainingByIdAsync(id);
            if (training == null) return NotFound();
            return View(training);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _trainingRepository.DeleteTrainingAsync(id);
            return RedirectToAction("Index");
        }
    }
}
