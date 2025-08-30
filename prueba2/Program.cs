// See https://aka.ms/new-console-template for more information
int op;
string resp;

Console.WriteLine("ingrese la su calificacion segun el numero de lista");
Console.WriteLine("1- 70 a 100");
Console.WriteLine("2- 50 a  69");
Console.WriteLine("3- menos de 50");
op = Convert.ToInt32(Console.ReadLine());

switch (op)
{
    case 1:
        resp = "aprobo";
        break;
    case 2:
        resp = "recuperacion";
        break;
    default:
        resp = "reprobo";
        break;
}

Console.WriteLine($"la respuesta es: {resp}");