
using ClinicSystem.Data.Context;
using ClinicSystem.Mapping;
using ClinicSystem.Repos.Classes;
using ClinicSystem.Repos.Interfaces;
using ClinicSystem.Services.Classes;
using ClinicSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            
            builder.Services.AddOpenApi();

            builder.Services.AddSwaggerGen();

            // App services registrations
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });
            builder.Services.AddScoped<IDoctorRepo, DoctorRepo>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();

            // End of registrations
            var app = builder.Build();
            await app.MigrateAndSeedAsync();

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
