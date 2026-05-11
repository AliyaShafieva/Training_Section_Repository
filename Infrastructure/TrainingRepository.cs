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
        Task<IEnumerable<Interactive_Details>> GetInteractiveDetailsByTrainingIdAsync(int trainingId);
        Task AddInteractiveDetailAsync(Interactive_Details detail);
        Task<Interactive_Details> GetDetailByStepAsync(int trainingId, int step);
        Task DeleteInteractiveDetailAsync(int id);
        Task<Interactive_Details> GetDetailByIdAsync(int id);
        Task UpdateInteractiveDetailAsync(Interactive_Details detail);
        Task<int> AddParametersAsync(Parameters parameters);
        Task<IEnumerable<Parameters>> GetParametersByDetailId(int detailId);
        

        Task UpdateParametersAsync(Parameters parameters);
        Task<Parameters> GetParametersByIdAsync(int id);
        Task<Parameters> GetParametersByIdAndInteractiveDetailId(int id, int interactiveDetailId);
        Task DeleteParametersAsync(int parametersId);
        Task DeleteParametersByInteractiveDetailsIdAsync(int interactiveDetailsId);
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

        //public async Task<IEnumerable<Interactive_Details>> GetInteractiveDetailsByTrainingIdAsync(int trainingId)
        //{
        //    var sql = "SELECT * FROM public.\"InteractiveDetails\" WHERE \"ID_Training\" = @TrainingId";
        //    return await _db.QueryAsync<Interactive_Details>(sql, new { TrainingId = trainingId });
        //}

        public async Task<IEnumerable<Interactive_Details>> GetInteractiveDetailsByTrainingIdAsync(int trainingId)
        {
            var sql = "SELECT* FROM public.\"InteractiveDetails\" WHERE \"ID_Training\" = @TrainingId ORDER BY \"Step\"";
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
            var sql = "UPDATE public.\"InteractiveDetails\" SET \"Step\" = @Step, \"Image\" = @Image, \"Text\" = @Text, \"Darken_overlay\" = @Darken_overlay WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, detail);
        }

        //public async Task UpdateInteractiveDetailWithEParametersAsync(Interactive_Details detail)
        //{
        //    var sql = "UPDATE public.\"InteractiveDetails\" SET \"ID_EParameters\" = @ID_EParameters WHERE \"ID\" = @ID";
        //    await _db.ExecuteAsync(sql, detail);
        //}


        public async Task<int> AddParametersAsync(Parameters parameters)
        {
            var sql = @"
            INSERT INTO public.""Parameters"" 
                (""Element"", ""Coordinates_X"", ""Coordinates_Y"", ""Width"", ""Height"", ""Radius"", ""Colour"", ""Font_Size"", ""Link"", ""Value"", ""ID_InteractiveDetails"", ""Opacity"", ""Border"", ""BorderColour"", ""Options"", ""TailPosition"") 
            VALUES 
                (@Element, @Coordinates_X, @Coordinates_Y, @Width, @Height, @Radius, @Colour, @Font_Size, @Link, @Value, @ID_InteractiveDetails, @Opacity, @Border, @BorderColour, @Options, @TailPosition) 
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
            var sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID_InteractiveDetails\" = @DetailId";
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
                ""Opacity"" = @Opacity,
                ""Border"" = @Border,
                ""BorderColour"" = @BorderColour,
                ""Options"" = @Options,
                ""TailPosition"" = @TailPosition
            WHERE ""ID"" = @ID"; 

            await _db.ExecuteAsync(sql, parameters);
        }

        public async Task<Parameters> GetParametersByIdAsync(int id)
        {
            const string sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID\" = @ID";
            return await _db.QueryFirstOrDefaultAsync<Parameters>(sql, new { ID = id });
        }

        public async Task<Parameters> GetParametersByIdAndInteractiveDetailId(int id, int interactiveDetailId)
        {
            var sql = "SELECT * FROM public.\"Parameters\" WHERE \"ID\" = @ID AND \"ID_InteractiveDetails\" = @ID_InteractiveDetails";
            return await _db.QueryFirstOrDefaultAsync<Parameters>(sql, new { Id = id, ID_InteractiveDetails = interactiveDetailId });
        }

        public async Task DeleteParametersAsync(int parametersId)
        {
            var sql = "DELETE FROM public.\"Parameters\" WHERE \"ID\" = @ID";
            await _db.ExecuteAsync(sql, new { ID = parametersId });
        }

        public async Task DeleteParametersByInteractiveDetailsIdAsync(int interactiveDetailsId)
        {
            var sql = "DELETE FROM public.\"Parameters\" WHERE \"ID_InteractiveDetails\" = @InteractiveDetailsId";
            await _db.ExecuteAsync(sql, new { InteractiveDetailsId = interactiveDetailsId });
        }
    }

}
