static void EsPar(int n)
{
    if(n %  2 == 0)
        Console.WriteLine("Es par");
    else
        Console.WriteLine("No es par");
}

Console.WriteLine("Ingrese un numero: ");
int n = int.Parse(Console.ReadLine());

EsPar(n);