using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () => "Hello World!");
app.MapGet("/api/game/test", Pep);
app.MapGet("/hearteated_gmail_com", CalcNOK);
app.MapRazorPages();
app.MapBlazorHub();

string? port = Environment.GetEnvironmentVariable("PORT");
if (port != null)
    app.Run($"http://0.0.0.0:{port}");
else
    app.Run();

string CalcNOK(string? x, string? y)
{
    BigInteger.TryParse(x, out BigInteger bigX);
    BigInteger.TryParse(y, out BigInteger bigY);
    if (bigX <= 0 || bigY <= 0) return "NaN";
    BigInteger NOD = BigInteger.GreatestCommonDivisor(bigX, bigY);
    Console.WriteLine($"Получены числа {bigX} и {bigY}");
    Console.WriteLine($"{bigX} относится к типу {bigX.GetType()}, {bigY} относится к типу {bigY.GetType()}");
    return $"{bigX / NOD * bigY}";
}

static IResult Pep() => Results.Ok(new { message = "Hello from C#!" });
