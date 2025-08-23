using MusicSchool.Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<DapperContext>();

// Servicio simple para testear
builder.Services.AddSingleton<PingService>();


var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { ok = true, app = "Panda.Api" }));
app.MapGet("/ping", (PingService svc) => Results.Ok(new { message = svc.Pong() }));


app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();


public class PingService
{
	public string Pong() => "pong";
}