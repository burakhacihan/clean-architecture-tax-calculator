var builder = WebApplication.CreateBuilder(args);

builder.ConfigureApiServices();

var app = builder.Build();

app.ConfigureApiApplication();

app.Run();