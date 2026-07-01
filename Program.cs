var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/", () => "net-bp-globaljson (buildpack + global.json SDK pin 9.0.301)");
app.Run();
