// See https://aka.ms/new-console-template for more information

int longi, varas, area;

Console.WriteLine("ingrese la longitud del terreno");
longi = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("ingrese las varas del terreno");
varas = Convert.ToInt32(Console.ReadLine());

area = longi * varas;

Console.WriteLine($"el area del terreno es: {area}");