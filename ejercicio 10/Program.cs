static void ImprimirRepetido(string texto, int veces)
{
    for (int i = 0; i < veces; i++)
    {
        Console.WriteLine(texto);
    }
}

Console.WriteLine("Ingrese un texto: ");
string texto  = Console.ReadLine();

Console.WriteLine("Cantidad de veces a repetir: ");
int veces = int.Parse(Console.ReadLine());

ImprimirRepetido(texto, veces);