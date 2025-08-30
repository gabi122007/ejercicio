// See https://aka.ms/new-console-template for more information
int dis, horas, vel;

Console.WriteLine("Ingrese la distancia recorrida:");
dis = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Ingrese la velocidad:");
vel = Convert.ToInt32(Console.ReadLine());

horas = dis / vel;
Console.WriteLine($"Las horas transcurridas son: {horas}");
