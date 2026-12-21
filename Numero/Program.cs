using System;

while (true)
{
    Console.WriteLine("\n1) Redondear al alza  2) Quitar decimales  3) Ecuación de 2.º grado  0) Salir");
    Console.Write("Opción: ");
    switch (Console.ReadLine())
    {
        case "1": Console.WriteLine(Math.Ceiling(Leer("Número: "))); break;
        case "2": Console.WriteLine(Math.Truncate(Leer("Número: "))); break;
        case "3": Ecuacion(Leer("a: "), Leer("b: "), Leer("c: ")); break;
        case "0": return;
        default: Console.WriteLine("Opción no válida"); break;
    }
}

static double Leer(string mensaje)
{
    double n;
    do Console.Write(mensaje);
    while (!double.TryParse(Console.ReadLine(), out n));
    return n;
}

static void Ecuacion(double a, double b, double c)
{
    if (a == 0) { Console.WriteLine("a no puede ser 0"); return; }
    double d = b * b - 4 * a * c;
    if (d < 0) { Console.WriteLine("No tiene soluciones reales"); return; }
    double x1 = (-b + Math.Sqrt(d)) / (2 * a);
    double x2 = (-b - Math.Sqrt(d)) / (2 * a);
    Console.WriteLine($"x1 = {x1}, x2 = {x2}");
}