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
            var sql = "SELECT * FROM public.\"TrainigsList\"";
            return await _db.QueryAsync<Training>(sql);
        }

        public async Task<Training> GetTrainingByIdAsync(int id)
        {
            var sql = "SELECT * FROM public.\"TrainigsList\" WHERE \"ID\" = @Id";
            return await _db.QuerySingleOrDefaultAsync<Training>(sql, new { Id = id });
        }

        public async Task AddTrainingAsync(Training training)
        {
            var sql = "INSERT INTO public.\"TrainigsList\" (\"TrainingName\", \"TrainingUrl\") VALUES (@TrainingName, @TrainingUrl)";
            await _db.ExecuteAsync(sql, training);
        }

        public async Task UpdateTrainingAsync(Training training)
        {
            var sql = "UPDATE public.\"TrainigsList\" SET \"TrainingName\" = @TrainingName, \"TrainingUrl\" = @TrainingUrl WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, training);
        }

        public async Task DeleteTrainingAsync(int id)
        {
            var sql = "DELETE FROM public.\"TrainigsList\" WHERE \"ID\" = @Id";
            await _db.ExecuteAsync(sql, new { Id = id });
        }
    }

}
