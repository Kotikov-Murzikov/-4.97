
Console.Write("Введите k: ");
double k = Convert.ToDouble(Console.ReadLine());

double r;
r = k - 9;
double s;
s = k - 189;
double w = (r - 1) / 2 + 10;
double o;
o = (s - 1) / 3 + 100;

double q = w / 10;
double u;
u = Math.Round(q, 0);
double c22;
c22 = w % 10;
double p;
p = Math.Round(c22, 0);

double i;
i = o / 100;
double c9 = Math.Round(i, 0);
double c = o / 10;
double l = Math.Round(c, 0) % 10;
double v = o % 10;
double x = Math.Round(v, 0);
double z;
z = r % 2;
double j = (s - 1) % 3;
/*double q = p + 1;
double u;
u = Math.Round(q, 0);
/*double y;
y = z + p;
/*double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (k <= 9)
{
    Console.WriteLine($"{k}.");
}
else if (9 < k & k <= 189 & z > 0)
{
    Console.WriteLine($"Десятки: {u}.");
}
else if (9 < k & k <= 189 & z == 0)
{
    Console.WriteLine($"Единицы: {p}.");
}
else if (k > 189 & j == 0)
{
    Console.WriteLine($"Сотни: {c9}.");
}
else if (k > 189 & j == 1)
{
    Console.WriteLine($"Десятки: {l}.");
}
else if (k > 189 & j == 2)
{
    Console.WriteLine($"Единицы: {x}.");
}
else
{
    Console.WriteLine($".");
}