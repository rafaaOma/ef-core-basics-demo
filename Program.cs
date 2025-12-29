var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

StudentEfDemo.Run();
app.MapGet("/", () => "Hello World!");

app.Run();
