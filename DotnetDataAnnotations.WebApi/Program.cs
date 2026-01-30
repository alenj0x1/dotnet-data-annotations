using DotnetDataAnnotations.WebApi.Common.Factories;
using DotnetDataAnnotations.WebApi.Common.Primitives;
using DotnetDataAnnotations.WebApi.Common.Results;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
//builder.Services.AddControllers();
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = (errorContext) =>
    {
        var errors = errorContext.ModelState.Values.SelectMany(v => v.Errors.Select(err => ErrorFactory.Validation("validation", err.ErrorMessage))).ToArray();
        var response = ServiceResult<Unit>.Failure(errors);

        return new BadRequestObjectResult(response);
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
// app.MapControllers();

app.MapControllers();

app.Run();