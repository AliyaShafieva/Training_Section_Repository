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

        //[HttpPost]
        //public async Task<IActionResult> UploadImage(int trainingId, int currentStep, string resolution, IFormFile image)
        //{
        //    if (image == null || image.Length == 0) return BadRequest("Изображение не загружено.");
        //    // 1. Сохранение файла
        //    var fileName = Path.GetFileName(image.FileName);
        //    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);
        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await image.CopyToAsync(stream);
        //    }
        //    // 2. Получаем или создаем StepTraining
        //    var step = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);
        //    if (step == null)
        //    {
        //        step = new StepTraining {
        //            ID_Training = trainingId,
        //            Step = currentStep 
        //        };
        //        await _trainingRepository.AddStepTrainingAsync(step);
        //        step = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);
        //    }
        //    // 3. Пытаемся найти существующую связь
        //    var details = await _trainingRepository.GetInteractiveDetailsByStepAsync(step.ID);
        //    if (details != null && details.ID_Image > 0)
        //    {
        //        // ОБНОВЛЕНИЕ существующей картинки
        //        var updatedImage = new Image
        //        {
        //            ID = details.ID_Image,
        //            Resolution = resolution,
        //            NameImage = $"/image/{fileName}"
        //        };
        //        await _trainingRepository.UpdateImageByIdAsync(updatedImage);
        //    }
        //    else
        //    {
        //        // СОЗДАНИЕ новой картинки и связки
        //        int newImageId = await _trainingRepository.AddImageAsync(new Image
        //        {
        //            Resolution = resolution,
        //            NameImage = $"/image/{fileName}"
        //        });
        //        // Если details == null, нужно создать связку, если details есть, но ID_Image был 0 - обновить связку
        //        if (details == null)
        //        {
        //            await _trainingRepository.AddInteractiveDetailsAsync(new InteractiveDetails
        //            {
        //                ID_StepTraining = step.ID,
        //                ID_Image = newImageId,
        //            });
        //        }
        //        else
        //        {
        //            details.ID_Image = newImageId;
        //            await _trainingRepository.UpdateInteractiveDetailsImageAsync(details); // Метод ниже
        //        }
        //    }
        //    return Json(new { imagePath = $"/image/{fileName}", imageName = fileName });
        //}
        [HttpPost]
        public async Task<IActionResult> UploadImage(int trainingId, int currentStep, string resolution, IFormFile image)
        {
            if (image == null) return BadRequest();
            // 1. Сохранение файла
            var fileName = Path.GetFileName(image.FileName);
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await image.CopyToAsync(stream);
            }
            // 2. Получаем или создаем StepTraining
            var step = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);
            if (step == null)
            {
                step = new StepTraining
                {
                    ID_Training = trainingId,
                    Step = currentStep
                };
                await _trainingRepository.AddStepTrainingAsync(step);
                step = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);
            }
            // 3. Ищем запись по Шагу И Разрешению
            var details = await _trainingRepository.GetInteractiveDetailsByStepAndResAsync(step.ID, resolution);

            // Если по разрешению ничего нет, попробуем найти любую запись для этого шага (включая пустую с ID_Image = 0)
            if (details == null)
            {
                var allStepDetails = await _trainingRepository.GetAllInteractiveDetailsByStepIdAsync(step.ID);
                details = allStepDetails.FirstOrDefault();
            }
            if (details != null)
            {
                // ОБНОВЛЕНИЕ
                if (details.ID_Image > 0)
                {
                    // Картинка существовала, обновляем путь
                    var existingImage = await _trainingRepository.GetImageByIdAsync(details.ID_Image);
                    existingImage.NameImage = $"/image/{fileName}";
                    await _trainingRepository.UpdateImageByIdAsync(existingImage);
                }
                else
                {
                    // Картинки не было (была пустая связь), создаем новую запись Image и привязываем
                    int newImageId = await _trainingRepository.AddImageAsync(new Image
                    {
                        Resolution = resolution,
                        NameImage = $"/image/{fileName}"
                    });
                    details.ID_Image = newImageId;
                    await _trainingRepository.UpdateInteractiveDetailsImageAsync(details);
                }
            }
            else
            {
                // СОЗДАНИЕ: если связи не было совсем
                int newImageId = await _trainingRepository.AddImageAsync(new Image
                {
                    Resolution = resolution,
                    NameImage = $"/image/{fileName}"
                });
                await _trainingRepository.AddInteractiveDetailsAsync(new InteractiveDetails
                {
                    ID_StepTraining = step.ID,
                    ID_Image = newImageId
                });
            }
            return Json(new { imagePath = $"/image/{fileName}", imageName = fileName });
        }

        //// Добавление и обновление картинки
        //[HttpPost]
        //public async Task<IActionResult> UploadImage(int trainingId, int currentStep, IFormFile image)
        //{
        //    if (image != null && image.Length > 0)
        //    {
        //        // Сохранение нового изображения в файловой системе
        //        var fileName = Path.GetFileName(image.FileName);
        //        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/image", fileName); //формирует имя файла и путь для его сохранения

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await image.CopyToAsync(stream); // запись изображения на диск
        //        }

        //        // Проверка на существование записи для текущего шага
        //        var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep);

        //        if (existingDetail != null)
        //        {
        //            // Обновление существующей записи в БД
        //            existingDetail.Image = $"/image/{fileName}";
        //            //existingDetail.Text = $"Описание изображения для шага {currentStep}"; 

        //            await _trainingRepository.UpdateStepTrainingAsync(existingDetail); 
        //        }
        //        else
        //        {
        //            // Создание нового объекта StepTraining
        //            var newDetail = new StepTraining
        //            {
        //                ID_Training = trainingId,
        //                Step = currentStep,
        //                Image = $"/image/{fileName}",
        //                //Text = $"Описание изображения для шага {currentStep}"
        //            };

        //            await _trainingRepository.AddStepTrainingAsync(newDetail);
        //        }

        //        return Json(new { imagePath = $"/image/{fileName}" });
        //    }

        //    return BadRequest("Изображение не загружено.");
        //}


        [HttpPost]
        public async Task<IActionResult> UpdateDetailText(int trainingId, int step, string text)
        {
            // Проверяем, существует ли запись для текущего шага
            var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);

            if (existingDetail == null)
            {
                return NotFound();
            }

            //// Обновляем текст
            //existingDetail.Text = text;

            // Сохраняем изменения в базе данных
            await _trainingRepository.UpdateStepTrainingAsync(existingDetail);

            return Ok();
        }

        //[HttpGet]
        //public async Task<IActionResult> GetDetailByStep(int trainingId, int step)
        //{
        //    var detail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
        //    if (detail != null)
        //    {
        //        return Json(new
        //        {
        //            image = detail.Image,
        //            //text = detail.Text
        //        });
        //    }
        //    return Json(new { image = "", text = "" }); 
        //}


        [HttpGet]
        public async Task<IActionResult> GetParametersByDetailId(int detailId)
        {
            var parameters = await _trainingRepository.GetParametersByDetailId(detailId);
            return Json(parameters);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteStep(int trainingId, int detailId)
        {
            var detail = await _trainingRepository.GetDetailByIdAsync(detailId);
            if (detail == null)
            {
                return NotFound();
            }

            await _trainingRepository.DeleteParametersByStepTrainingIdAsync(detail.ID);
            await _trainingRepository.DeleteInteractiveDetailsByStepTrainingIdAsync(detail.ID);

            await _trainingRepository.DeleteStepTrainingAsync(detailId);

            var remainingDetails = (await _trainingRepository.GetStepTrainingByTrainingIdAsync(trainingId)).OrderBy(x => x.Step).ToList();

            for (int i = 0; i < remainingDetails.Count(); i++)
            {
                remainingDetails[i].Step = i + 1;
                await _trainingRepository.UpdateStepTrainingAsync(remainingDetails[i]);
            }

            return Ok(); // Возврат успешного ответа
        }

        [HttpGet]
        public async Task<IActionResult> GetStepTrainingByTrainingId(int trainingId)
        {
            var details = await _trainingRepository.GetStepTrainingByTrainingIdAsync(trainingId);
            return Json(details);
        }


        [HttpPost]
        public async Task<IActionResult> SaveButtonParameters(int trainingId, int step, int buttonId, [FromBody] SaveButtonRequest request)
        {
            if (ModelState.IsValid)
            {
                // Проверка на существование записи детализации для текущего шага
                var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);

                if (existingDetail != null)
                {
                    // Для обновления или создания нового параметра кнопки
                    if (buttonId > 0) // Если buttonId больше 0, то мы обновляем существующий параметр
                    {
                        // Проверка на существование параметров кнопки
                        var existingParameters = await _trainingRepository.GetParametersByIdAndStepTrainingId(buttonId, existingDetail.ID);
                        Console.WriteLine($"Request Parameters: ID={buttonId}, Step={step}, TrainingId={trainingId}");

                        if (existingParameters != null)
                        {
                            // Обновление существующего параметра кнопки
                            existingParameters.Coordinates_X = request.Parameters.Coordinates_X;
                            existingParameters.Coordinates_Y = request.Parameters.Coordinates_Y;
                            existingParameters.Width = request.Parameters.Width;
                            existingParameters.Height = request.Parameters.Height;
                            existingParameters.Radius = request.Parameters.Radius;
                            // Проверка на null и установка цвета по умолчанию
                            var color = string.IsNullOrEmpty(request.Parameters.Colour) ? "#000000" : request.Parameters.Colour;
                            var rgb = hexToRgb(color);
                            existingParameters.Colour = $"{rgb.r},{rgb.g},{rgb.b}";
                            //existingParameters.Colour = request.Parameters.Colour;
                            existingParameters.Font_Size = request.Parameters.Font_Size;
                            existingParameters.Link = request.Parameters.Link;
                            existingParameters.Value = request.Parameters.Value;
                            existingParameters.Opacity = request.Parameters.Opacity;
                            existingParameters.Border = request.Parameters.Border;
                            existingParameters.Border_Colour = request.Parameters.Border_Colour;
                            existingParameters.Options = request.Parameters.Options;
                            existingParameters.Tail_Position = request.Parameters.Tail_Position;
                            // Сохранение изменений
                            await _trainingRepository.UpdateParametersAsync(existingParameters);
                            Console.WriteLine("Button parameters updated successfully.");
                        }
                        else
                        {
                            return NotFound("Parameters not found for the specified button.");
                        }
                    }
                    else // Если buttonId == 0, создаем новый параметр
                    {
                        var color = string.IsNullOrEmpty(request.Parameters.Colour) ? "#000000" : request.Parameters.Colour;
                        var rgb = hexToRgb(color);
                        var newParameters = new Parameters
                        {
                            Element = request.Parameters.Element,
                            Coordinates_X = request.Parameters.Coordinates_X,
                            Coordinates_Y = request.Parameters.Coordinates_Y,
                            Width = request.Parameters.Width,
                            Height = request.Parameters.Height,
                            Radius = request.Parameters.Radius,
                            Colour = $"{rgb.r},{rgb.g},{rgb.b}",
                            //Colour = request.Parameters.Colour,
                            Font_Size = request.Parameters.Font_Size,
                            Link = request.Parameters.Link,
                            Value = request.Parameters.Value,
                            ID_StepTraining = existingDetail.ID, // Сохраняем ID шага
                            Opacity = request.Parameters.Opacity,
                            Border = request.Parameters.Border,
                            Border_Colour = request.Parameters.Border_Colour,
                            Options = request.Parameters.Options,
                            Tail_Position = request.Parameters.Tail_Position,
                        };

                        // Сохранение нового параметра кнопки
                        await _trainingRepository.AddParametersAsync(newParameters);
                        Console.WriteLine("Button parameters saved successfully.");
                    }
                }
                else
                {
                    Console.WriteLine("Interactive detail not found for the provided step.");
                    return NotFound("Interactive detail not found.");
                }

                return Ok();
            }
            return BadRequest(ModelState);
        }

        private (int r, int g, int b) hexToRgb(string hex)
        {
            hex = hex.Replace("#", "");
            int r = int.Parse(hex.Substring(0, 2), System.Globalization.NumberStyles.HexNumber);
            int g = int.Parse(hex.Substring(2, 2), System.Globalization.NumberStyles.HexNumber);
            int b = int.Parse(hex.Substring(4, 2), System.Globalization.NumberStyles.HexNumber);
            return (r, g, b);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteButton(int elementId)
        {
            // Получаем кнопку по ID
            Console.WriteLine($"Запрос на удаление элемента с ID: {elementId}");
            var element = await _trainingRepository.GetParametersByIdAsync(elementId);
            if (element == null)
            {
                Console.WriteLine($"Элемент с ID {elementId} не найден.");
                return NotFound(); // Если кнопка не найдена, возвращаем 404
            }

            // Удаляем кнопку
            await _trainingRepository.DeleteParametersAsync(elementId);
            Console.WriteLine($"Элемент с ID {elementId} успешно удален.");


            return Ok(); // Возвращаем 200 OK при успешном удалении
        }



        [HttpGet]
        public async Task<IActionResult> GetElementsByStep(int trainingId, int step)
        {
            var currentDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
            if (currentDetail == null)
            {
                return Json(new List<Parameters>());
            }

            var parameters = await _trainingRepository.GetParametersByDetailId(currentDetail.ID);

            // Отладка: Проверить полученные параметры
            if (parameters == null || !parameters.Any())
            {
                Console.WriteLine("Нет параметров для текущей детали (ID: " + currentDetail.ID + ")");
            }

            return Json(parameters);
        }

        [HttpPost]
        public async Task<IActionResult> AddDarkenOverlay(int trainingId, int step)
        {
            // Проверка на существование записи для текущего шага
            var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);
            Console.WriteLine($"Request Parameters:  , TrainingId={trainingId}, Step={step}");

            if (existingDetail != null)
            {
                // Обновление существующей записи в БД
                existingDetail.Darken_overlay = "rgba(0, 0, 0, 0.5)"; // устанавливаем затемнение

                await _trainingRepository.UpdateStepTrainingAsync(existingDetail);
            }
            else
            {
                // Создание нового объекта StepTraining
                var newDetail = new StepTraining
                {
                    ID_Training = trainingId,
                    Step = step,
                    Darken_overlay = "rgba(0, 0, 0, 0.5)" // сохраняем затемнение
                };

                await _trainingRepository.AddStepTrainingAsync(newDetail);
            }

            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> RemoveDarkenOverlay(int trainingId, int step)
        {
            var existingDetail = await _trainingRepository.GetDetailByStepAsync(trainingId, step);

            if (existingDetail != null)
            {
                existingDetail.Darken_overlay = null; // Убираем затемнение
                await _trainingRepository.UpdateStepTrainingAsync(existingDetail);
            }

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> InsertStepAfter(int trainingId, int currentStep)
        {
            // 1. Получаем все существующие детали обучения
            var allDetails = (await _trainingRepository.GetStepTrainingByTrainingIdAsync(trainingId))
                             .OrderBy(d => d.Step).ToList();
            // 2. Сдвигаем все шаги, которые имеют номер > currentStep 
            foreach (var detail in allDetails.Where(d => d.Step > currentStep).OrderByDescending(d => d.Step))
            {
                detail.Step += 1;
                await _trainingRepository.UpdateStepTrainingAsync(detail);
            }
            // 3. Создаем новый шаг
            var newStep = new StepTraining
            {
                ID_Training = trainingId,
                Step = currentStep + 1
            };
            await _trainingRepository.AddStepTrainingAsync(newStep);
            // 4. ВАЖНО: Получаем ID только что созданного шага, чтобы создать связь
            var createdStep = await _trainingRepository.GetDetailByStepAsync(trainingId, currentStep + 1);

            if (createdStep != null)
            {
                // Создаем пустую запись в InteractiveDetails, чтобы фронтенд увидел связь и показал контейнер
                await _trainingRepository.AddInteractiveDetailsAsync(new InteractiveDetails
                {
                    ID_StepTraining = createdStep.ID,
                    ID_Image = 0 // Используем 0, чтобы показать системе, что картинки пока нет, но связь существует
                });
            }
            return Ok();
            //// 1. Получаем все существующие детали обучения
            //var allDetails = (await _trainingRepository.GetStepTrainingByTrainingIdAsync(trainingId))
            //                 .OrderBy(d => d.Step).ToList();
            //// 2. Сдвигаем все шаги, которые имеют номер > currentStep (идем с конца, чтобы не было конфликтов уникальности)
            //foreach (var detail in allDetails.Where(d => d.Step > currentStep).OrderByDescending(d => d.Step))
            //{
            //    detail.Step += 1;
            //    await _trainingRepository.UpdateStepTrainingAsync(detail);
            //}
            //// 3. Создаем новый шаг сразу после текущего
            //var newStep = new StepTraining
            //{
            //    ID_Training = trainingId,
            //    Step = currentStep + 1,

            //};
            //await _trainingRepository.AddStepTrainingAsync(newStep);
            //return Ok();
        }

    }


    
}

