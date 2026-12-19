using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
app.MapGet("/hearteated_gmail_com", CalcNOK);

string? port = Environment.GetEnvironmentVariable("PORT");

if (port != null)
{
    app.Run($"http://0.0.0.0:{port}");
}
else
{
    app.Run();
}

string CalcNOK(string? x, string? y)
{
    BigInteger.TryParse(x, out BigInteger bigX);
    BigInteger.TryParse(y, out BigInteger bigY);
    if(bigX <= 0 || bigY <= 0)
    {
        return "NaN";
    }
    BigInteger NOD = BigInteger.GreatestCommonDivisor(bigX, bigY);

    Console.WriteLine($"ѕолучены числа {bigX} и {bigY}");
    Console.WriteLine($"{bigX} относитс€ к типу {bigX.GetType()}, {bigY} относитс€ у типу {bigY.GetType()}");

    return $"{bigX / NOD * bigY}";
}