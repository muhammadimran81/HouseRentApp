using HouseRentApp.Data;
using HouseRentApp.Dtos;
using HouseRentApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HouseRentApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddCors();

            var connectionString = builder.Configuration.GetConnectionString("DataContext") ?? throw new InvalidOperationException("Connection string 'DataContext' not found.");
            builder.Services.AddDbContext<HouseDBContext>(options => options.UseSqlServer(connectionString));
            builder.Services.AddScoped<IHouseRepository, HouseRepository>();
            builder.Services.AddScoped<IBidRepository, BidRepository>();
            // Add services to the container.


            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontend", policy =>
                {
                    policy.WithOrigins("http://localhost:3000") // your frontend URL
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            //app.UseCors(builder => builder.
            //WithOrigins("https://localhost:3000")
            //.AllowAnyMethod()
            //.AllowAnyHeader());

            app.UseCors("AllowFrontend");

            //app.UseCors(p => p.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod().AllowCredentials());

            app.UseHttpsRedirection();       // 1. Redirect HTTP ? HTTPS
            app.UseStaticFiles();            // 2. Serve static files
            app.UseRouting();                // 3. Match routes
            app.UseAuthentication();         // 4. Who are you?
            app.UseAuthorization();          // 5. Authorization middleware first

            //app.MapGet("/HouseEntities", (IHouseRepository repo) => repo.GetAll()) // 6. Then map minimal API endpoints
            //    .Produces<HouseDto[]>(StatusCodes.Status200OK);
            //app.MapGet("/HouseEntities/{houseId:int}", async (int houseId, IHouseRepository repo) =>
            //{
            //var house = await repo.Get(houseId);
            //if (house == null)
            
            //    return Results.Problem($"House with Id {houseId} not found.",
            //        statusCode: 404);
            //    return Results.Ok(house);
            //}).ProducesProblem(404).Produces<HouseDetailDto>(StatusCodes.Status200OK);        

        
            app.MapControllers();   // 7. Then map controllers

            app.Run();              //8. Always run last
        }
    }
}
