// See https://aka.ms/new-console-template for more information
int op;

Console.WriteLine("Ingrese un año: ");
op = Convert.ToInt32(Console.ReadLine());

if ((op % 4 == 0 && op % 100 != 0) || (op % 400 == 0))
{
    Console.WriteLine("Es año bisiesto");
}
else
{
    Console.WriteLine("No es año bisiesto");
}
