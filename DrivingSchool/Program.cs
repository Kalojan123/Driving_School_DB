using Driving_School_Core.Interfaces;
using Driving_School_Core.Services;
using Driving_School_DB;
using Driving_School_DB.Configurations;
using Driving_School_DB.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DrivingSchool
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<DrivingSchoolDbContext>(options =>
            options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddIdentity<User, IdentityRole<Guid>>().AddEntityFrameworkStores<DrivingSchoolDbContext>().AddDefaultTokenProviders();
            builder.Services.AddScoped<IDrivingInstructorService, DrivingInstructorService>();
            builder.Services.AddScoped<IClientService, ClientService>();
            builder.Services.AddScoped<ICarService, CarService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())

            {

                var services = scope.ServiceProvider;



                var roleManager = services

                    .GetRequiredService<RoleManager<IdentityRole<Guid>>>();



                var userManager = services

                    .GetRequiredService<UserManager<User>>();



                await IdentitySeeder.SeedRolesAsync(roleManager);



                await IdentitySeeder.SeedAdminAsync(userManager, app.Configuration["Admin:Password"]!);

            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=DrivingInstructor}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
