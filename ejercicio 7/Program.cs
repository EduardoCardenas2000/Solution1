static void MostrarDoble(int n)
{
    Console.WriteLine("El doble es: " + (n * 2));
}

Console.WriteLine("Ingrese un numero: ");
int n = int.Parse(Console.ReadLine());

MostrarDoble(n);