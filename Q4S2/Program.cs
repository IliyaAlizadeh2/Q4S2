//iliya alizadeh
//question 4


Console.WriteLine("Enter coordinates for p1 (x y): ");
var p1 = ReadPoint();

Console.WriteLine("Enter coordinates for p2 (x y): ");
var p2 = ReadPoint();

Console.WriteLine("Enter coordinates for p3 (x y): ");
var p3 = ReadPoint();

bool onLine = IsCollinear(p1, p2, p3);

Console.WriteLine(onLine
    ? "onLine"
    : "OutLine");

static (double x, double y) ReadPoint()
{
    string[] parts = Console.ReadLine()!.Trim().Split();
    double x = double.Parse(parts[0]);
    double y = double.Parse(parts[1]);
    return (x, y);
}

static bool IsCollinear((double x, double y) p1, (double x, double y) p2, (double x, double y) p3)
{
    double result = (p2.x - p1.x) * (p3.y - p1.y) - (p2.y - p1.y) * (p3.x - p1.x);
    return Math.Abs(result) < 1e-9;
}