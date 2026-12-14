using SIMS.Core.Entities;
using SIMS.Core.Interfaces;
using SIMS.Core.Models;
using SIMS.Infrastructure.Repositories;
using SIMS.Infrastructure.Security;
using SIMS.Services;
using SIMS.Services.Validators;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();

string dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);

string studentsCsv = Path.Combine(dataDir, "students_100k.csv");
string coursesCsv = Path.Combine(dataDir, "courses.csv");
string enrollmentsCsv = Path.Combine(dataDir, "enrollments.csv");
string usersCsv = Path.Combine(dataDir, "users.csv");

builder.Services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
builder.Services.AddSingleton<IStudentRepository>(_ => new CsvStudentRepository(studentsCsv));
builder.Services.AddSingleton<ICourseRepository>(_ => new CsvCourseRepository(coursesCsv));
builder.Services.AddSingleton<IEnrollmentRepository>(_ => new CsvEnrollmentRepository(enrollmentsCsv));
builder.Services.AddSingleton<IUserRepository>(_ => new CsvUserRepository(usersCsv));

builder.Services.AddScoped<IStudentValidator, StudentValidator>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication("SimsCookieAuth")
    .AddCookie("SimsCookieAuth", opt =>
    {
        opt.LoginPath = "/Account/Login";
        opt.AccessDeniedPath = "/Account/AccessDenied";
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Seed default RBAC users and initial courses if empty
using (var scope = app.Services.CreateScope())
{
    var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
    if (await userRepo.GetByEmailAsync("admin@uni.edu.vn") is null)
    {
        await userRepo.AddAsync(new UserAccountRecord("ADM-001", "System Administrator", "admin@uni.edu.vn", hasher.HashPassword("Admin@123"), "Admin"));
        await userRepo.AddAsync(new UserAccountRecord("FAC-001", "Dinh Van Dong", "faculty@uni.edu.vn", hasher.HashPassword("Faculty@123"), "Faculty"));
        await userRepo.AddAsync(new UserAccountRecord("STU-000001", "Pham The An", "student@uni.edu.vn", hasher.HashPassword("Student@123"), "Student"));
    }

    var courseRepo = scope.ServiceProvider.GetRequiredService<ICourseRepository>();
    if ((await courseRepo.GetAllAsync()).Count == 0)
    {
        await courseRepo.AddAsync(new Course("CS101", "Applied Programming and Design Principles", 4, 40, "FAC-001"));
        await courseRepo.AddAsync(new Course("CS204", "Data Structures and Algorithms", 4, 35, "FAC-001"));
        await courseRepo.AddAsync(new Course("SE301", "Enterprise Software Architecture", 3, 30, "FAC-001"));
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Students}/{action=Index}/{id?}");

app.Run();

public partial class Program { } // Exposed for WebApplicationFactory integration tests
