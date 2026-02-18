using CGPACalculator.Implementation.Repository;
using CGPACalculator.Implementation.Service;
using CGPACalculator.Interface.Repository;
using CGPACalculator.Interface.Service;
using CGPACalculator.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<CGPAContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("CGPAContext"),
        new MySqlServerVersion(new Version(8,0,32))
    ));


builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();
app.UseStaticFiles();
// app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Course}/{action=Index}/{id?}");
    // .WithStaticAssets();


app.Run();
