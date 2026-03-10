static void Mayor(int a, int b)
{
    if(a>b)
        Console.WriteLine("El mayor es: " + a);
    else
        Console.WriteLine("El mayor es: "+ b);
}

Console.WriteLine("Ingrese 1er numero: ");
int a = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese 2do numero: ");
int b = int.Parse(Console.ReadLine());

Mayor(a, b);