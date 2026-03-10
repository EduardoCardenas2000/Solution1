static void Multiplicar(int a, int b)
{
    Console.WriteLine("Producto: " + (a * b));
}

Console.WriteLine("Ingrese 1er numero: ");
int a = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese 2do numero: ");
int b = int.Parse(Console.ReadLine());

Multiplicar(a, b);