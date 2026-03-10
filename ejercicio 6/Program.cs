static void Saludar(string nombre)
{
    Console.WriteLine("Hola " + nombre);
}

Console.WriteLine("Ingrese su nombre: ");
string nombre = Console.ReadLine();

Saludar(nombre);