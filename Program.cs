using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using TheaterBoxOffice.BLL;
using TheaterBoxOffice.DAL;
using TheaterBoxOffice.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TheaterContext>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ITheaterService, TheaterService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider.GetRequiredService<ITheaterService>();
    service.SeedData();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI(c => 
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Theater API V1");
    c.RoutePrefix = string.Empty;
});

app.MapControllers();
app.Run();