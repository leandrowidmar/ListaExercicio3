using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuarRodando = true;
            while (continuarRodando)
            {


                Console.WriteLine("Seecione de 1-7 para fazer uma das opções de operações matemáticas");
                Console.WriteLine("1 SOMA");
                Console.WriteLine("2 SUBTRAÇÃO");
                Console.WriteLine("3 MULTIPLICAÇÃO");
                Console.WriteLine("4 DIVISÃO");
                Console.WriteLine("5 Potencia");
                Console.WriteLine("6 Raiz Quadrada");
                Console.WriteLine("7 Porcentagem");
                Console.WriteLine("Sair, DIGITE 0");
                string respostaMenu = Console.ReadLine();
                
                if(respostaMenu == "0")
                {
                    Console.WriteLine("Saindo da calculadora...");
                    break;
                }

                    Console.WriteLine("Digite seu primeiro número: ");
                    string numeroUmTexto = Console.ReadLine();
                    double.TryParse(numeroUmTexto, out double numeroUm);
                    Console.WriteLine("Digite seu segundo número: ");
                    string numeroDoisTexto = Console.ReadLine();
                    double.TryParse(numeroDoisTexto, out double numeroDois);

                    double a = numeroUm;
                    double b = numeroDois;


                switch (respostaMenu)
                {

                    case "1":

                        double resultadSoma = Calculadora.Somar(a, b);
                        Console.WriteLine($"Sua resposta é: {resultadSoma}\n");
                        break;

                    case "2":
                        double resultadSubtracao = Calculadora.Subtrair(a, b);
                        Console.WriteLine($"Sua resposta é: {resultadSubtracao}\n");
                        break;

                    case "3":
                        double resultadoMultiplicacao = Calculadora.Multiplicacao(a, b);
                        Console.WriteLine($"Sua resposta é: {resultadoMultiplicacao}\n");
                        break;

                    case "4":
                        double resultadoDivisao = Calculadora.Divisao(a, b);
                        Console.WriteLine($"Sua resposta é: {resultadoDivisao}\n");
                        break;
                    case "5":
                        double resultadoPotencia = Calculadora.Potencia(a, b);
                        Console.WriteLine($"Sua resposta é: {resultadoPotencia:f2}\n");
                        break;
                    case "6":
                        double resultadoRaiz = Calculadora.RaizQuadrada(a, b);
                        Console.WriteLine($"A RaizQudrada de {a} é {resultadoRaiz:f2}");
                        break;

                    case "7":
                        double resultadoPorcentagem = Calculadora.Porcentagem(a, b);
                        Console.WriteLine($"{b}% de {a} é {resultadoPorcentagem:f2}\n");
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.\n");
                        break;
                      
                }

            }
        }


        public static class Calculadora
        {

            public static double Somar(double a, double b)
            {
                return a + b;
            }
            public static double Subtrair(double a, double b)
            {
                return a - b;
            }
            public static double Multiplicacao(double a, double b)
            {
                return a * b;
            }
            public static double Divisao(double a, double b)
            {
                if (b == 0)
                {
                    Console.WriteLine("Erro: Não é possível dividir por zero.");
                    return 0;
                }
                return a / b;
            }
            public static double Potencia(double a, double b)
            {
                double resultadoP = Math.Pow(a, b);
                return resultadoP;
            }
            public static double RaizQuadrada(double a, double b)
            {
                double ResultadoA = Math.Sqrt(a);
                return ResultadoA;
            }

            public static double Porcentagem(double valor, double percentual)
            {
                return valor * percentual / 100.0;
            }
        }
    }
}