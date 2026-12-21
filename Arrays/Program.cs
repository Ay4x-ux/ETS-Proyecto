using System;
using System.Linq;

double[] datos = LeerArray();
while (true)
{
    Console.WriteLine("\n1) Máximo  2) Mínimo  3) Mediana  4) Media  5) Ordenar");
    Console.WriteLine("6) Desviación típica  7) Binarizar  8) Nuevo array  0) Salir");
    Console.Write("Opción: ");
    switch (Console.ReadLine())
    {
        case "1": Console.WriteLine(datos.Max()); break;
        case "2": Console.WriteLine(datos.Min()); break;
        case "3": Console.WriteLine(Mediana(datos)); break;
        case "4": Console.WriteLine(datos.Average()); break;
        case "5": Console.WriteLine(string.Join(" ", datos.OrderBy(x => x))); break;
        case "6": Console.WriteLine(Desviacion(datos)); break;
        case "7": Console.WriteLine(string.Join(" ", Binarizar(datos, LeerNumero("n: ")))); break;
        case "8": datos = LeerArray(); break;
        case "0": return;
        default: Console.WriteLine("Opción no válida"); break;
    }
}

static double LeerNumero(string mensaje)
{
    double n;
    do Console.Write(mensaje);
    while (!double.TryParse(Console.ReadLine(), out n));
    
    return n;
}

static double[] LeerArray()
{
    int total;
    do Console.Write("¿Cuántos elementos? ");
    while (!int.TryParse(Console.ReadLine(), out total) || total < 1);
    var a = new double[total];
    for (int i = 0; i < total; i++) a[i] = LeerNumero($"Elemento {i + 1}: ");
    return a;
}

static double Mediana(double[] a)
{
    var o = a.OrderBy(x => x).ToArray();
    int m = o.Length / 2;
    return o.Length % 2 == 1 ? o[m] : (o[m - 1] + o[m]) / 2;
}

static double Desviacion(double[] a)
{
    double media = a.Average();
    return Math.Sqrt(a.Average(x => (x - media) * (x - media)));
}

static int[] Binarizar(double[] a, double n) => a.Select(x => x < n ? 0 : 1).ToArray();