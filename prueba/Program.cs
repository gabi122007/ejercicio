// See https://aka.ms/new-console-template for more information

int num;
Console.WriteLine("programa para saber si un numero es positivo, negativo o cero");
Console.WriteLine("ingresa un número: ");
num = Convert.ToInt32(Console.ReadLine());

if (num > 0)
{
    Console.WriteLine("numero positivo");
}
else if (num == 0)
{
    Console.WriteLine("numero igual a cero");
}
else
{
    Console.WriteLine("numero negativo");
}