using Core;
using Dapper;
using System.Data;
using System.Reflection.Metadata;

namespace Infrastructure
{
    public interface ITrainingRepository
    {
        Task<IEnumerable<Training>> GetAllTrainingsAsync();
        Task<Training> GetTrainingByIdAsync(int id);
        Task AddTrainingAsync(Training training);
        Task UpdateTrainingAsync(Training training);
        Task DeleteTrainingAsync(int id);

        Task<IEnumerable<StepTraining>> GetStepTrainingByTrainingIdAsync(int trainingId);
        Task AddStepTrainingAsync(StepTraining detail);
        Task<StepTraining> GetDetailByStepAsync(int trainingId, int step);
        Task DeleteStepTrainingAsync(int id);
        Task<StepTraining> GetDetailByIdAsync(int id);
        Task UpdateStepTrainingAsync(StepTraining detail);

        Task<int> AddParametersAsync(Parameters parameters);
        Task<IEnumerable<Parameters>> GetParametersByDetailId(int detailId);
        Task UpdateParametersAsync(Parameters parameters);
        Task<Parameters> GetParametersByIdAsync(int id);
        Task<Parameters> GetParametersByIdAndStepTrainingId(int id, int stepTrainingId);
        Task DeleteParametersAsync(int parametersId);
        Task DeleteParametersByStepTrainingIdAsync(int StepTrainingId);

        Task<int> AddImageAsync(Image image);
        Task AddInteractiveDetailsAsync(InteractiveDetails details);
        Task<int> GetImageIdByStepAsync(int stepTrainingId);
        Task UpdateImageByIdAsync(Image image);
        Task<Image> GetImageByIdAsync(int imageId);

        Task<InteractiveDetails> GetInteractiveDetailsByStepAsync(int stepTrainingId);
        Task<InteractiveDetails> GetInteractiveDetailsByStepAndResAsync(int stepId, string resolution);
        Task<IEnumerable<InteractiveDetails>> GetAllInteractiveDetailsByStepIdAsync(int stepId);
        Task UpdateInteractiveDetailsImageAsync(InteractiveDetails details);
        Task DeleteInteractiveDetailsByStepTrainingIdAsync(int stepTrainingId);
    }

    public class TrainingRepository : ITrainingRepository
    {
        private readonly IDbConnection _db;

        public TrainingRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Training>> GetAllTrainingsAsync()
        {
            var sql = "SELECT * FROM public.\"Trainings\"";
            return await _db.QueryAsync<Training>(sql);
        }

        public async Task<Training> GetTrainingByIdAsync(int id)
        {
            var sql = "SELECT * FROM public.\"Trainings\" WHERE \"ID\" = @Id";
            return await _db.QuerySingleOrDefaultAsync<Training>(sql, new { Id = id });
        }

        public async Task AddTrainingAsync(Training training)
        {
            var sql = "INSERT INTO public.\"Trainings\" (\"TrainingName\") VALUES (@TrainingName)";
            await _db.ExecuteAsync(sql, training);
        }

        public async Task UpdateTrainingAsync(Training training)
        {
            var sql = "UPDATE public.\"Trainings\" SET \"TrainingName\" = @TrainingName WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, training);
        }

        public async Task DeleteTrainingAsync(int id)
        {
            var sql = "DELETE FROM public.\"Trainings\" WHERE \"ID\" = @Id";
            await _db.ExecuteAsync(sql, new { Id = id });
        }

        //public async Task<IEnumerable<StepTraining>> GetStepTrainingByTrainingIdAsync(int trainingId)
        //{
        //    var sql = "SELECT * FROM public.\"StepTraining\" WHERE \"ID_Training\" = @TrainingId";
        //    return await _db.QueryAsync<StepTraining>(sql, new { TrainingId = trainingId });
        //}

        public async Task<IEnumerable<StepTraining>> GetStepTrainingByTrainingIdAsync(int trainingId)
        {
            var sql = "SELECT* FROM public.\"TrainingsSteps\" WHERE \"ID_Training\" = @TrainingId ORDER BY \"Step\"";
            return await _db.QueryAsync<StepTraining>(sql, new { TrainingId = trainingId });
        }

        public async Task AddStepTrainingAsync(StepTraining detail)
        {
            var sql = "INSERT INTO public.\"TrainingsSteps\" (\"ID_Training\", \"Step\") VALUES (@ID_Training, @Step)";
            await _db.ExecuteAsync(sql, detail);
        }

        public async Task<StepTraining> GetDetailByStepAsync(int trainingId, int step)
        {
            var sql = "SELECT * FROM public.\"TrainingsSteps\" WHERE \"ID_Training\" = @ID_Training AND \"Step\" = @Step";
            return await _db.QueryFirstOrDefaultAsync<StepTraining>(sql, new { ID_Training = trainingId, Step = step });
        }


        public async Task DeleteStepTrainingAsync(int detailId)
        {
            var sql = "DELETE FROM public.\"TrainingsSteps\" WHERE \"ID\" = @DetailId";
            await _db.ExecuteAsync(sql, new { DetailId = detailId });
        }

        public async Task<StepTraining> GetDetailByIdAsync(int id)
        {
            var sql = "SELECT * FROM public.\"TrainingsSteps\" WHERE \"ID\" = @Id";
            return await _db.QueryFirstOrDefaultAsync<StepTraining>(sql, new { Id = id });
        }

        //public async Task UpdateStepTrainingAsync(StepTraining detail)
        //{
        //    var sql = "UPDATE public.\"StepTraining\" \"ID_Training\" = @ID_Training, \"Step\" = @Step, \"Image\" = @Image, \"Text\" = @Text, \"ID_EParameters\" = @ID_EParameters WHERE \"ID\" = @ID";
        //    await _db.ExecuteAsync(sql, detail);
        //}

        public async Task UpdateStepTrainingAsync(StepTraining detail)
        {
            var sql = "UPDATE public.\"TrainingsSteps\" SET \"Step\" = @Step, \"Darken_overlay\" = @Darken_overlay WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, detail);
        }

        //public async Task UpdateInteractiveDetailWithEParametersAsync(StepTraining detail)
        //{
        //    var sql = "UPDATE public.\"StepTraining\" SET \"ID_EParameters\" = @ID_EParameters WHERE \"ID\" = @ID";
        //    await _db.ExecuteAsync(sql, detail);
        //}


        public async Task<int> AddParametersAsync(Parameters parameters)
        {
            var sql = @"
            INSERT INTO public.""Parameters"" 
                (""Element"", ""Coordinates_X"", ""Coordinates_Y"", ""Width"", ""Height"", ""Radius"", ""Colour"", ""Font_Size"", ""Link"", ""Value"", ""ID_StepTraining"", ""Opacity"", ""Border"", ""Border_Colour"", ""Options"", ""Tail_Position"") 
            VALUES 
                (@Element, @Coordinates_X, @Coordinates_Y, @Width, @Height, @Radius, @Colour, @Font_Size, @Link, @Value, @ID_StepTraining, @Opacity, @Border, @Border_Colour, @Options, @Tail_Position) 
                 RETURNING ""ID""";

            return await _db.ExecuteScalarAsync<int>(sql, parameters);
        }

        //public async Task<int> AddParametersAsync(Parameters parameters)
        //{
        //    var sql = "INSERT INTO public.\"Parameters\" (\"Element\", \"Coordinates_X\", \"Coordinates_Y\", \"Width\", \"Height\", \"Radius\", \"Colour\", \"Font_Size\", \"Link\", \"Value\") VALUES (@Element, @Coordinates_X, @Coordinates_Y, @Width, @Height, @Radius, @Colour, @Font_Size, @Link, @Value) RETURNING \"ID\"";
        //    return await _db.ExecuteScalarAsync<int>(sql, parameters);
        //}

        public async Task<IEnumerable<Parameters>> GetParametersByDetailId(int detailId)
        {
            var sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID_StepTraining\" = @DetailId";
            return await _db.QueryAsync<Parameters>(sql, new { DetailId = detailId });
        }

        public async Task UpdateParametersAsync(Parameters parameters)
        {
            var sql = @"
            UPDATE public.""Parameters""
            SET ""Element"" = @Element,
                ""Coordinates_Y"" = @Coordinates_Y,
                ""Coordinates_X"" = @Coordinates_X,
                ""Width"" = @Width,
                ""Height"" = @Height,
                ""Radius"" = @Radius,
                ""Colour"" = @Colour,
                ""Font_Size"" = @Font_Size,
                ""Link"" = @Link,
                ""Value"" = @Value,
                ""ID_StepTraining"" = @ID_StepTraining,
                ""Opacity"" = @Opacity,
                ""Border"" = @Border,
                ""Border_Colour"" = @Border_Colour,
                ""Options"" = @Options,
                ""Tail_Position"" = @Tail_Position
            WHERE ""ID"" = @ID"; 

            await _db.ExecuteAsync(sql, parameters);
        }

        public async Task<Parameters> GetParametersByIdAsync(int id)
        {
            const string sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID\" = @ID";
            return await _db.QueryFirstOrDefaultAsync<Parameters>(sql, new { ID = id });
        }

        public async Task<Parameters> GetParametersByIdAndStepTrainingId(int id, int stepTrainingId)
        {
            var sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID\" = @ID AND \"ID_StepTraining\" = @ID_StepTraining";
            return await _db.QueryFirstOrDefaultAsync<Parameters>(sql, new { Id = id, ID_StepTraining = stepTrainingId });
        }

        public async Task DeleteParametersAsync(int parametersId)
        {
            var sql = "DELETE FROM public.\"Parameters\" WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, new { ID = parametersId });
        }

        public async Task DeleteParametersByStepTrainingIdAsync(int StepTrainingId)
        {
            var sql = "DELETE FROM public.\"Parameters\" WHERE \"ID_StepTraining\" = @StepTrainingId";
            await _db.ExecuteAsync(sql, new { StepTrainingId = StepTrainingId });
        }

        public async Task<int> AddImageAsync(Image image)
        {
            var sql = @"INSERT INTO public.""Images"" (""Resolution"", ""NameImage"") 
                VALUES (@Resolution, @NameImage) RETURNING ""ID""";
            return await _db.ExecuteScalarAsync<int>(sql, image);
        }
        public async Task AddInteractiveDetailsAsync(InteractiveDetails details)
        {
            // Если ID_Image равен 0, передаем null, иначе передаем ID_Image
            var imageId = details.ID_Image > 0 ? (object)details.ID_Image : DBNull.Value;

            var sql = @"INSERT INTO public.""InteractiveDetails"" (""ID_StepTraining"", ""ID_Image"") 
                VALUES (@ID_StepTraining, @ID_Image)";

            await _db.ExecuteAsync(sql, new
            {
                details.ID_StepTraining,
                ID_Image = imageId
            });
        }

        public async Task<int> GetImageIdByStepAsync(int stepTrainingId)
        {
            var sql = "SELECT \"ID_Image\" FROM public.\"InteractiveDetails\" WHERE \"ID_StepTraining\" = @StepTrainingId LIMIT 1";
            return await _db.ExecuteScalarAsync<int>(sql, new { StepTrainingId = stepTrainingId });
        }
        public async Task UpdateImageByIdAsync(Image image)
        {
            var sql = @"UPDATE public.""Images"" SET ""Resolution"" = @Resolution, ""NameImage"" = @NameImage WHERE ""ID"" = @ID";
            await _db.ExecuteAsync(sql, image);
        }

        public async Task<InteractiveDetails> GetInteractiveDetailsByStepAsync(int stepTrainingId)
        {
            var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID_StepTraining\" = @StepTrainingId LIMIT 1";
            return await _db.QueryFirstOrDefaultAsync<InteractiveDetails>(sql, new { StepTrainingId = stepTrainingId });
        }
        public async Task<InteractiveDetails> GetInteractiveDetailsByStepAndResAsync(int stepId, string resolution)
        {
            // Нужно сделать JOIN с таблицей Image, чтобы проверить разрешение
            var sql = @"SELECT id.* FROM public.""InteractiveDetails"" id
                JOIN public.""Images"" i ON id.""ID_Image"" = i.""ID""
                WHERE id.""ID_StepTraining"" = @StepId AND i.""Resolution"" = @Resolution LIMIT 1";
            return await _db.QueryFirstOrDefaultAsync<InteractiveDetails>(sql, new { StepId = stepId, Resolution = resolution });
        }

        public async Task<IEnumerable<InteractiveDetails>> GetAllInteractiveDetailsByStepIdAsync(int stepId)
        {
            var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID_StepTraining\" = @StepId";
            return await _db.QueryAsync<InteractiveDetails>(sql, new { StepId = stepId });
        }

        public async Task<Image> GetImageByIdAsync(int imageId)
        {
            var sql = "SELECT * FROM public.\"Images\" WHERE \"ID\" = @Id";
            return await _db.QueryFirstOrDefaultAsync<Image>(sql, new { Id = imageId });
        }
        public async Task UpdateInteractiveDetailsImageAsync(InteractiveDetails details)
        {
            var sql = @"UPDATE public.""InteractiveDetails"" SET ""ID_Image"" = @ID_Image WHERE ""ID"" = @ID";
            await _db.ExecuteAsync(sql, details);
        }

        public async Task DeleteInteractiveDetailsByStepTrainingIdAsync(int stepTrainingId)
        {
            var sql = "DELETE FROM public.\"InteractiveDetails\" WHERE \"ID_StepTraining\" = @StepTrainingId";
            await _db.ExecuteAsync(sql, new { StepTrainingId = stepTrainingId });
        }
    }

}
