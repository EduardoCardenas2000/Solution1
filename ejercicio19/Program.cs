static bool EsMultiplo(int n, int m)
{
    if (n % m == 0)
        return true;

    else 
        return false;
}

Console.WriteLine("Ingrese numerador: ");
int n = int.Parse(Console.ReadLine());

Console.WriteLine("Ingrese denominador: ");
int  m = int.Parse(Console.ReadLine());

bool resultado = EsMultiplo(n, m);

Console.WriteLine(resultado);