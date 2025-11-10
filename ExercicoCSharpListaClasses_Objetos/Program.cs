using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicoCSharpListaClasses_Objetos
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("Digite seu nome: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Digite sua idade");
            string idadeS = Console.ReadLine();     
            int.TryParse(idadeS, out int idade);

            Pessoa P1 = new Pessoa
            {
                nome = nome,
                idade = idade
            };

            P1.ApresentarSe();                
            P1.EhMaiorDeIdade();

            Console.WriteLine("Digite seu nome: ");
            string nome1 = Console.ReadLine();
            Console.WriteLine("Digite sua idade");
            string idadeS1 = Console.ReadLine();
            int.TryParse(idadeS1, out int idade1);

            Pessoa P2 = new Pessoa
            {
                nome = nome1,
                idade = idade1
            };

            P2.ApresentarSe();
            P2.EhMaiorDeIdade();
            /////
            ///
            Console.WriteLine("Digite seu nome: ");
            string nome2 = Console.ReadLine();
            Console.WriteLine("Digite sua idade");
            string idadeS2 = Console.ReadLine();
            int.TryParse(idadeS2, out int idade2);

            Pessoa P3 = new Pessoa
            {
                nome = nome2,
                idade = idade2
            };

            P3.ApresentarSe();
            P3.EhMaiorDeIdade();

        }
    }
        public class Pessoa
        {
           
            public string nome{get; set;}
            public int idade{ get; set;}
            public string email{get;set;}

            public void ApresentarSe()
            {
                Console.WriteLine($"Olá, meu nome {nome} e tenho {idade} anos");
                Console.ReadLine();
            }

            public bool EhMaiorDeIdade()
            {
                if(idade >= 18){
                Console.WriteLine($"Maior de idade");
                return true;
                }
            else {
                Console.WriteLine($"Menor de idade");

                return false;
                 }
            }

        }

    
    
}

