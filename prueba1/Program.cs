// See https://aka.ms/new-console-template for more information

int calificacion;
Console.WriteLine("ingrese su calificacion: ");
calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 70 && calificacion <= 100)
{
    Console.WriteLine("aprobo");
}
else if (calificacion > 50 && calificacion < 69)
{
    Console.WriteLine("recuperacion");
}
else
{
    Console.WriteLine("reprobo");
}