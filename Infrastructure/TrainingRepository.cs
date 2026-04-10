using Core;
using Dapper;
using System.Data;

namespace Infrastructure
{
    public interface ITrainingRepository
    {
        Task<IEnumerable<Training>> GetAllTrainingsAsync();
        Task<Training> GetTrainingByIdAsync(int id);
        Task AddTrainingAsync(Training training);
        Task UpdateTrainingAsync(Training training);
        Task DeleteTrainingAsync(int id);
        Task<IEnumerable<Interactive_Details>> GetInteractiveDetailsByTrainingIdAsync(int trainingId);
        Task AddInteractiveDetailAsync(Interactive_Details detail);
        Task<Interactive_Details> GetDetailByStepAsync(int trainingId, int step);
        Task DeleteInteractiveDetailAsync(int id);
        Task<Interactive_Details> GetDetailByIdAsync(int id);
        Task UpdateInteractiveDetailAsync(Interactive_Details detail);
        Task<int> AddParametersAsync(Parameters parameters);
        Task<IEnumerable<Parameters>> GetParametersByDetailId(int detailId);
        Task AddInteractiveDetailWithParametersAsync(Interactive_Details detail, Parameters parameters);
        Task UpdateInteractiveDetailWithEParametersAsync(Interactive_Details detail);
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

        public async Task<IEnumerable<Interactive_Details>> GetInteractiveDetailsByTrainingIdAsync(int trainingId)
        {
            var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID_Training\" = @TrainingId";
            return await _db.QueryAsync<Interactive_Details>(sql, new { TrainingId = trainingId });
        }

        public async Task AddInteractiveDetailAsync(Interactive_Details detail)
        {
            var sql = "INSERT INTO public.\"InteractiveDetails\" (\"ID_Training\", \"Step\", \"Image\", \"Text\") VALUES (@ID_Training, @Step, @Image, @Text)";
            await _db.ExecuteAsync(sql, detail);
        }

        public async Task<Interactive_Details> GetDetailByStepAsync(int trainingId, int step)
        {
            var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID_Training\" = @ID_Training AND \"Step\" = @Step";
            return await _db.QueryFirstOrDefaultAsync<Interactive_Details>(sql, new { ID_Training = trainingId, Step = step });
        }


        public async Task DeleteInteractiveDetailAsync(int detailId)
        {
            var sql = "DELETE FROM public.\"InteractiveDetails\" WHERE \"ID\" = @DetailId";
            await _db.ExecuteAsync(sql, new { DetailId = detailId });
        }

        public async Task<Interactive_Details> GetDetailByIdAsync(int id)
        {
            var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID\" = @Id";
            return await _db.QueryFirstOrDefaultAsync<Interactive_Details>(sql, new { Id = id });
        }

        //public async Task UpdateInteractiveDetailAsync(Interactive_Details detail)
        //{
        //    var sql = "UPDATE public.\"InteractiveDetails\" \"ID_Training\" = @ID_Training, \"Step\" = @Step, \"Image\" = @Image, \"Text\" = @Text, \"ID_EParameters\" = @ID_EParameters WHERE \"ID\" = @ID";
        //    await _db.ExecuteAsync(sql, detail);
        //}

        public async Task UpdateInteractiveDetailAsync(Interactive_Details detail)
        {
            var sql = "UPDATE public.\"InteractiveDetails\" SET \"Step\" = @Step, \"Image\" = @Image, \"Text\" = @Text WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, detail);
        }

        public async Task UpdateInteractiveDetailWithEParametersAsync(Interactive_Details detail)
        {
            var sql = "UPDATE public.\"InteractiveDetails\" SET \"ID_EParameters\" = @ID_EParameters WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, detail);
        }

        public async Task<int> AddParametersAsync(Parameters parameters)
        {
            var sql = "INSERT INTO public.\"Parameters\" (\"Element\", \"Coordinates_X\", \"Coordinates_Y\", \"Width\", \"Height\", \"Radius\", \"Colour\", \"Font_Size\", \"Link\", \"Value\") VALUES (@Element, @Coordinates_X, @Coordinates_Y, @Width, @Height, @Radius, @Colour, @Font_Size, @Link, @Value) RETURNING \"ID\"";
            return await _db.ExecuteScalarAsync<int>(sql, parameters);
        }

        public async Task<IEnumerable<Parameters>> GetParametersByDetailId(int detailId)
        {
            var sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID\" = @DetailId";
            return await _db.QueryAsync<Parameters>(sql, new { DetailId = detailId });
        }

        public async Task AddInteractiveDetailWithParametersAsync(Interactive_Details detail, Parameters parameters)
        {
            using var transaction = _db.BeginTransaction();
            try
            {
                // Сначала добавьте параметры и получите ID
                detail.ID_EParameters = await AddParametersAsync(parameters); // Сохранение параметров и сохранение ID

                // Затем добавьте деталь с установленным ID_EParameters
                var sql = "INSERT INTO public.\"InteractiveDetails\" (\"ID_Training\", \"Step\", \"Image\", \"Text\", \"ID_EParameters\") VALUES (@ID_Training, @Step, @Image, @Text, @ID_EParameters)";
                await _db.ExecuteAsync(sql, detail, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }

}
