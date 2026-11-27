using System;

class Program
{
static void adicao(double numero1, double numero2)
{
double resultado = numero1 + numero2;
Console.WriteLine("Resultado: " + resultado);
}

static void subtracao(double numero1, double numero2)
{
double resultado = numero1 - numero2;
Console.WriteLine("Resultado: " + resultado);
}

static void multiplicacao(double numero1, double numero2)
{
double resultado = numero1 * numero2;
Console.WriteLine("Resultado: " + resultado);
}

static void divisao(double numero1, double numero2)
{
if (numero2 == 0)
{
Console.WriteLine("Erro! Não é possível dividir números por zero.");
}
else
{
double resultado = numero1 / numero2;
Console.WriteLine("Resultado: " + resultado);
}
}

static void Main()
{
int opcoescalculo;

do
{
Console.WriteLine("\nCalculadora");
Console.WriteLine("1 - Adição");
Console.WriteLine("2 - Subtração");
Console.WriteLine("3 - Multiplicação");
Console.WriteLine("4 - Divisão");
Console.WriteLine("0 - Sair");
Console.Write("\nOpção: ");

opcoescalculo = int.Parse(Console.ReadLine());

if (opcoescalculo >= 1 && opcoescalculo <= 4)
{
    Console.Write("Digite o primeiro número: ");
double numero1 = double.Parse(Console.ReadLine());

Console.Write("Digite o segundo número: ");
double numero2 = double.Parse(Console.ReadLine());

switch (opcoescalculo)
{
case 1:
adicao(numero1, numero2);
break;

case 2:
subtracao(numero1, numero2);
break;

case 3:
multiplicacao(numero1, numero2);
break;

case 4:
divisao(numero1, numero2);
break;
}
}
else if (opcoescalculo != 0)
{
Console.WriteLine("Opção inválida!");
}

} while (opcoescalculo != 0);

Console.WriteLine("Calculadora encerrada!");
}
}