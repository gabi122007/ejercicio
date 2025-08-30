// See https://aka.ms/new-console-template for more information
int dis, horas, vel;

Console.WriteLine("Ingrese la velocidad:");
vel = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Ingrese las horas:");
horas = Convert.ToInt32(Console.ReadLine());

dis = horas * vel;
Console.WriteLine($"La distancia transcurridas es: {dis}");