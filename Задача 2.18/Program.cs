
Console.Write("Введите число x: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите число y: ");
double y = Convert.ToDouble(Console.ReadLine());
double a;
a = (x + ((2 + y)/Math.Pow(x, 2)))/(y + (1/Math.Sqrt(Math.Pow(x, 2) + 10)));
double c = Math.Round(a, 2);
Console.WriteLine($"При значениях x = {x} и y = {y} функция 1 будет равна {c}");

double b;
b = 7.25 * Math.Sin(x) - Math.Abs(y);
double w = Math.Round(b, 2);
Console.WriteLine($"При значениях x = {x} и y = {y} функция 2 будет равна {w}");