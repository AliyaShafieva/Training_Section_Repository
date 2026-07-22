using Infrastructure;
using Dapper;
using Npgsql; // Если вы используете PostgreSQL
using System.Data;

namespace Training_Section.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Регистрация сервисов
            builder.Services.AddControllersWithViews();

            // Регистрация ITrainingRepository
            builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();

            // Регистрация IDbConnection
            builder.Services.AddScoped<IDbConnection>(provider =>
                new NpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=InteractiveLearning}/{action=Index}/{id?}");

            // Маршрут для админки
            app.MapControllerRoute(
                name: "admin",
                pattern: "Admin/{controller=Admin}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
