static void EsPositivo(int n)
{
    if (n > 0)
        Console.WriteLine("Es positivo");
    else
        Console.WriteLine("Es negativo");
}

Console.WriteLine("Ingrese un numero: ");
int n = int.Parse(Console.ReadLine());

EsPositivo(n);