// See https://aka.ms/new-console-template for more information
int altura, longitud, ancho, volumen;

Console.WriteLine("ingrese la longitud");
longitud = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ingrese la altura");
altura = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ingrese el ancho");
ancho = Convert.ToInt32(Console.ReadLine());

volumen = longitud * altura * ancho;

Console.WriteLine($"el volumen es de: {volumen}");

