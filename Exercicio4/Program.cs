using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercicio4
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuarRodando = true;
            while (continuarRodando) 
            {
                Console.WriteLine("Escolha uma das opções de calculo");
                Console.WriteLine("SOMA + ', 1");
                Console.WriteLine("SUBTRAÇÃO - ', 2");
                Console.WriteLine("MULTIPLICAÇÃO *', 3");
                Console.WriteLine("DIVISÃO /', 4");
                Console.WriteLine("Potencia , 5");
                Console.WriteLine("Raiz Quadrada, 6");
                Console.WriteLine("Porcentagem, 7");
                Console.WriteLine("Sair, 0");
                string respostaMenu = Console.ReadLine();
                double a = 3;
                double b = 5;
                
                switch(respostaMenu){
                    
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

                    case "0":
                        continuarRodando = false;
                        Console.WriteLine("Saindo da calculadora...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.\n");
                        break;

                }


                //RaizQuadrada(double numero) - validar >= 0
                //Porcentagem(double valor, double percentual)
            }
        }
        public static class Calculadora
        {
            //Somar(double a, double b)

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
                return (valor * percentual) / 100.0;
            }
        }
    }
}
