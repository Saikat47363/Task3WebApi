
using System.Numerics;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

bool IsNatural(string? s, out BigInteger value)
{
    value = BigInteger.Zero;

    if (string.IsNullOrEmpty(s))
        return false;

    // Only positive integer digits are accepted
    foreach (char c in s)
    {
        if (c < '0' || c > '9')
            return false;
    }

    if (!BigInteger.TryParse(
        s,
        NumberStyles.None,
        CultureInfo.InvariantCulture,
        out value))
        return false;

    return value > 0;
}

BigInteger Gcd(BigInteger a, BigInteger b)
{
    while (b != 0)
    {
        BigInteger temp = b;
        b = a % b;
        a = temp;
    }

    return a;
}

app.MapGet("/firozmahmudsaikat_gmail_com",
    (string? x, string? y) =>
    {
        if (!IsNatural(x, out BigInteger a) ||
            !IsNatural(y, out BigInteger b))
        {
            return Results.Text("NaN", "text/plain");
        }

        BigInteger gcd = Gcd(a, b);
        BigInteger lcm = (a / gcd) * b;

        return Results.Text(
            lcm.ToString(CultureInfo.InvariantCulture),
            "text/plain");
    });

app.Run();
