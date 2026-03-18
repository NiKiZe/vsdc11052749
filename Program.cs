var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();
app.UseHttpsRedirection();

app.MapGet("/data", () => Results.Json("teststring"));
app.MapPost("/data", async (HttpRequest request) =>
{
	using var reader = new StreamReader(request.Body, System.Text.Encoding.UTF8);
	string rawBody = await reader.ReadToEndAsync();

	Console.WriteLine($"Raw Data: {rawBody}");

	if (rawBody.Contains(@""""""))
	{
		throw new Exception("data is invalid double qouted");
	}
});

app.Run();

public record MyData(string data);
