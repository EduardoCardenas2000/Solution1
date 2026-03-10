static void Dividir(double a, double b)
{
    Console.WriteLine("Resultado: " + (a / b));
}

Console.WriteLine("Ingrese 1er numero: ");
double a = double.Parse(Console.ReadLine());

Console.WriteLine("Ingrese 2do numero: ");
double b = double.Parse(Console.ReadLine());

Dividir(a, b);