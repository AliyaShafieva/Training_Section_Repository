using Microsoft.AspNetCore.Mvc;
using Infrastructure;
using Core;
using System.Threading.Tasks;
using Training_Section.Models;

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
                    existingDetail.Text = $"Описание изображения для шага {currentStep}"; 

                    await _trainingRepository.UpdateInteractiveDetailAsync(existingDetail); 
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

            if (detail == null)
            {
                return NotFound();
            }

            return Json(new
            {
                image = detail.Image,
                text = detail.Text,
                parametersId = detail.ID_EParameters // Возвращаем ID_EParameters
            });
        }

        //[HttpGet]
        //public async Task<IActionResult> GetDetailByStep(int trainingId, int step)
        //{
        //    var detail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
        //    //var parameters = await _trainingRepository.GetParametersByDetailId(detail.ID_EParameters);

        //    return Json(new
        //    {
        //        image = detail.Image,
        //        text = detail.Text
        //        //parameters // Возвращаем параметры кнопок, если есть
        //    });
        //}

        [HttpGet]
        public async Task<IActionResult> GetParametersByDetailId(int detailId)
        {
            var parameters = await _trainingRepository.GetParametersByDetailId(detailId);
            return Json(parameters);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteStep(int trainingId, int detailId)
        {
            var detail = await _trainingRepository.GetDetailByIdAsync(detailId);
            if (detail == null)
            {
                return NotFound();
            }

            await _trainingRepository.DeleteInteractiveDetailAsync(detailId);
            var remainingDetails = await _trainingRepository.GetInteractiveDetailsByTrainingIdAsync(trainingId);

            for (int i = 0; i < remainingDetails.Count(); i++)
            {
                var item = remainingDetails.ElementAt(i);
                item.Step = i + 1;
                await _trainingRepository.UpdateInteractiveDetailAsync(item);
            }

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetInteractiveDetailsByTrainingId(int trainingId)
        {
            var details = await _trainingRepository.GetInteractiveDetailsByTrainingIdAsync(trainingId);
            return Json(details);
        }

        [HttpPost]
        public async Task<IActionResult> SaveButtonParameters(int trainingId, int step, [FromBody] SaveButtonRequest request)
        {
            if (ModelState.IsValid)
            {
                // Создание нового параметра кнопки
                var parameters = new Parameters
                {
                    Element = request.Parameters.Element,
                    Coordinates_X = request.Parameters.Coordinates_X,
                    Coordinates_Y = request.Parameters.Coordinates_Y,
                    Width = request.Parameters.Width,
                    Height = request.Parameters.Height,
                    Radius = request.Parameters.Radius,
                    Colour = request.Parameters.Colour,
                    Font_Size = request.Parameters.Font_Size,
                    Link = request.Parameters.Link,
                    Value = request.Parameters.Value
                };

                // Сохранение параметров кнопки и получение её ID
                int parameterId = await _trainingRepository.AddParametersAsync(parameters);
                Console.WriteLine($"Parameter ID: {parameterId}");


                // Проверка на существование записи детализации для текущего шага
                Console.WriteLine($"TrainingId: {trainingId}, CurrentStep: {step}");
                var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
                Console.WriteLine($"Existing detail found: {existingDetail != null}");

                if (existingDetail != null)
                {
                    // Если запись существует, обновляем FIELD ID_EParameters
                    existingDetail.ID_EParameters = parameterId;
                    await _trainingRepository.UpdateInteractiveDetailWithEParametersAsync(existingDetail); // Обновляем запись
                    Console.WriteLine("Updated existing detail.");
                }
                //else
                //{
                //    // Если запись не существует, создаем новую
                //    var newDetail = new Interactive_Details
                //    {
                //        ID_Training = trainingId,
                //        Step = step,
                //        ID_EParameters = parameterId // Устанавливаем ID_EParameters
                //                                     // Другие поля можете установить по желанию
                //    };

                //    await _trainingRepository.AddInteractiveDetailAsync(newDetail);
                //}

                return Ok();
            }
            Console.WriteLine("ModelState is invalid.");
            return BadRequest(ModelState);
        }

        //if (ModelState.IsValid)
        //{
        //    var parameters = new Parameters
        //    {
        //        Element = request.Parameters.Element,
        //        Coordinates_X = request.Parameters.Coordinates_X,
        //        Coordinates_Y = request.Parameters.Coordinates_Y,
        //        Width = request.Parameters.Width,
        //        Height = request.Parameters.Height,
        //        Radius = request.Parameters.Radius,
        //        Colour = request.Parameters.Colour,
        //        Font_Size = request.Parameters.Font_Size,
        //        Link = request.Parameters.Link,
        //        Value = request.Parameters.Value
        //    };

        //    await _trainingRepository.AddParametersAsync(parameters);
        //    int parameterId = parameters.ID;

        //    // Связать параметры с записью Interactive_Details
        //    var detail = await _trainingRepository.GetDetailByStepAsync(request.TrainingId, request.Step);
        //    if (detail != null)
        //    {
        //        detail.ID_EParameters = parameterId; // Обновляем параметр
        //        await _trainingRepository.UpdateInteractiveDetailAsync(detail);
        //    }
        //    else
        //    {
        //        // Создать новый шаг, если нужный не был найден
        //        var newDetail = new Interactive_Details
        //        {
        //            ID_Training = request.TrainingId,
        //            Step = request.Step,
        //            ID_EParameters = parameterId
        //        };
        //        await _trainingRepository.AddInteractiveDetailAsync(newDetail);
        //    }

        //    return Ok();
        //}

        //return BadRequest(ModelState);
        //}

        //[HttpPost]
        //public async Task<IActionResult> AddDetail(Interactive_Details detail, Parameters parameters)
        //{
        //    // Вызов нового метода добавления детали и параметров
        //    await _trainingRepository.AddInteractiveDetailWithParametersAsync(detail, parameters);

        //    return Ok();
        //}

    }
    
}

