using ECommerceProject.Api;
using ECommerceProject.Api.Extentions;
using ECommerceProject.Application;
using ECommerceProject.Application.Profiles;
using ECommerceProject.Domain.Contracts;
using ECommerceProject.Infrastructure;
using Microsoft.Extensions.FileProviders;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddPresentation();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.Configure<UrlSettings>(builder.Configuration.GetSection("UrlSettings"));
builder.Services.AddApplication();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await app.SeedDataAndMigrateAsync();
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath, "Files")),
    RequestPath = "/Files"
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();



app.Run();





