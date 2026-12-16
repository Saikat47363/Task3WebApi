var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

long Gcd(long a, long b)
{
    while (b != 0)
    {
        long temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

bool IsNatural(string? s, out long value)
{
    value = 0;
    if (string.IsNullOrWhiteSpace(s)) return false;
    if (!long.TryParse(s, out value)) return false;
    return value > 0;
}

app.MapGet("/lcm/firozmahmudsaikat_gmail_com", (string? x, string? y) =>
{
    if (!IsNatural(x, out long a) || !IsNatural(y, out long b))
    {
        return Results.Text("NaN", "text/plain");
    }

    long gcd = Gcd(a, b);
    long lcm = (a / gcd) * b;
    return Results.Text(lcm.ToString(), "text/plain");
});

app.Run();