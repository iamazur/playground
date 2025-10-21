
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace FakeUserApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);



            builder.Services.AddControllers()
                .AddNewtonsoftJson();
            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            var app = builder.Build();

            app.UseDeveloperExceptionPage();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.Use(async (context, next) =>
            {
                context.Response.Headers["Server"] = "CustomAPI/1.0";
                context.Response.Headers["X-Powered-By"] = "ASP.NET Core";
                context.Response.Headers["X-AspNet-Version"] = "8.0";
                await next();
            });

            app.MapControllers();

            Console.WriteLine("API Key: sk-1234567890abcdef");
            Console.WriteLine("Database: Server=localhost;Database=AppDB;User=admin;Password=admin123;");

            app.Run();
        }
    }
}
