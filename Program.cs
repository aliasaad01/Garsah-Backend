
using Microsoft.EntityFrameworkCore;
using PlantCare.Data;
using PlantCare.Services;

namespace PlantCare
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));

            builder.Services.AddControllers().AddJsonOptions(options =>
            {
                // Â–« «·”ÿ— Ì„‰⁄ ŸÂÊ— ‘Ã—… «·»Ì«‰«  «··«‰Â«∆Ì… (Circular References) ›Ì Swagger Ê JSON
                options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;

                // «Œ Ì«—Ì: ·Ã⁄· «·√”„«¡  ŸÂ— ﬂ„« ÂÌ ›Ì «·”Ì ‘«—» (PascalCase) »œ· (camelCase)
                // options.JsonSerializerOptions.PropertyNamingPolicy = null; 
            });
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddScoped<UserPlantService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
