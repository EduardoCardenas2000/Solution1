static void MostrarCuadrado(int n)
{
    Console.WriteLine("El cuadrado es: " + (n * n));
}

Console.WriteLine("Ingrese un numero: ");
int n = int.Parse(Console.ReadLine());

MostrarCuadrado(n);