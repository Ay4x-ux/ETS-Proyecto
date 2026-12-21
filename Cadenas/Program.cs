using System;
using System.Linq;

while (true)
{
    Console.WriteLine("\n1) Palíndromo  2) Mayúsculas y minúsculas  3) Contar letra");
    Console.WriteLine("4) Repetir dos textos  5) Duplicar letras  6) Borrar apariciones  0) Salir");
    Console.Write("Opción: ");
    switch (Console.ReadLine())
    {
        case "1":
            string limpio = new string(Leer("Texto: ").ToLower().Where(char.IsLetterOrDigit).ToArray());
            Console.WriteLine(limpio.SequenceEqual(limpio.Reverse()) ? "Es palíndromo" : "No es palíndromo");
            break;
        case "2":
            string nombre = Leer("Nombre: ");
            Console.WriteLine(nombre.ToUpper());
            Console.WriteLine(nombre.ToLower());
            break;
        case "3":
            string texto = Leer("Texto: ").ToLower();
            char letra = char.ToLower(Leer("Letra: ")[0]);
            Console.WriteLine(texto.Count(c => c == letra));
            break;
        case "4":
            string a = Leer("Primer texto: "), b = Leer("Segundo texto: ");
            if (a == b) { Console.WriteLine("Deben ser distintos"); break; }
            int veces;
            do Console.Write("Veces: ");
            while (!int.TryParse(Console.ReadLine(), out veces) || veces < 1);
            Console.WriteLine(string.Join(" ", Enumerable.Repeat($"{a} {b}", veces)));
            break;
        case "5":
            Console.WriteLine(string.Concat(Leer("Texto: ")
                .Select(c => char.IsLetter(c) ? new string(c, 2) : c.ToString())));
            break;
        case "6":
            string origen = Leer("Texto: "), quitar = Leer("Texto a borrar: ");
            Console.WriteLine(origen.Replace(quitar, "", StringComparison.OrdinalIgnoreCase).Trim());
            break;
        case "0": return;
        default: Console.WriteLine("Opción no válida"); break;
    }
}

static string Leer(string mensaje)
{
    string t;
    do { Console.Write(mensaje); t = Console.ReadLine() ?? ""; }
    while (t.Length == 0);
    return t;
}