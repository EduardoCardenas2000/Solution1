static void MenorDeTres(int a, int b, int c)
{
    int menor = a;

    if (b< menor)
        menor = b;

    if (c < menor)
        menor = c;

    Console.WriteLine("El menor es: " + menor);
}

Console.WriteLine("numero 1: ");
int a = int.Parse(Console.ReadLine());

Console.WriteLine("numnero 2: ");
int  b = int.Parse(Console.ReadLine());

Console.WriteLine("numero 3: ");
int  c = int.Parse(Console.ReadLine());

MenorDeTres(a, b, c);