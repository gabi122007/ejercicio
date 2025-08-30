// See https://aka.ms/new-console-template for more information
int leche, vacas, volumen, baldes;

Console.WriteLine("ingrese la cantidad de vacas ordeñadas");
vacas = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ingrese la cantidad aproximada litros producidos por vaca");
volumen = Convert.ToInt32(Console.ReadLine());

leche = vacas * volumen;
baldes = leche / 20;

Console.WriteLine($"la cantidad de baldes es : {baldes}");
