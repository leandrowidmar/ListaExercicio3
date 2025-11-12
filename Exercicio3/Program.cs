using System;
using System.Drawing;

        namespace Exercicio3
        {
            class Program
            {
                static void Main(string[] args)
                {
             
                    Produto alfajorDulceLeche = new Produto("Alfajor", 2.00m, 90, "Alimento", 1000, 180.00m);


                    Console.WriteLine("Exibir extrato");
                    alfajorDulceLeche.ExibirDetalhes();


                }
            }

                public class Produto
                {
                public string Nome;
                public decimal Preco {get; set;}
                public int QuantidadeEstoque{get; private set;} 
                public string Categoria{get; set;}
                public int CodigoProduto{get; set;} 
        
                public decimal ValorTotalEstoque{get; private set;} 
                

                public Produto(string nome, decimal preco, int quantidadeEstoque, string categoria, int codigoProduto, decimal valorEstoque)
                {
                    this.Nome = nome;

                       if(Preco <= 0)
                       {
                        this.Preco = preco;
                       }
                        else
                       {
                        Console.WriteLine("Valor inválido");
                       }
                    this.QuantidadeEstoque = quantidadeEstoque;
                    this.Categoria = categoria;

                    Random random = new Random();

                    this.CodigoProduto = codigoProduto;

                    codigoProduto = random.Next(1000, 10000);
                    {         
                    Console.WriteLine($"ID: {CodigoProduto}, Nome do Produto: {Nome}");
                    }

                }


                public void calcularValorDoEstoque(
                    )
                {
                    if (QuantidadeEstoque * Preco >= 0)
                    {
                        ValorTotalEstoque = QuantidadeEstoque * Preco;
                        Console.WriteLine($"Valor total em estoque: {ValorTotalEstoque}");
                    }
                }

                
                public void AdicionarEstoque(int quantidade)
                {
                    if(quantidade > 0)
                    {
                        QuantidadeEstoque++;
                    }
                else
                {
                Console.WriteLine("Quantidade invalida");
                }

                }
                
                public void RemoverEstoque(int quantidade)
                {
                    if(QuantidadeEstoque == quantidade)
                    {
                         
                        QuantidadeEstoque--;
                        
                    }
                    else
                    {
                        
                    Console.WriteLine("Quandtidade inválida");
                    }

                }
                
                public decimal AplicarDesconto(decimal percentual)
                {
                    
                decimal desconto = Preco * percentual / 100;
                decimal valorComDesconto = Preco - desconto;
                

                return valorComDesconto;
                }
                
                public void ExibirDetalhes()
                {

                Console.WriteLine("--- Extrato do alfajor ---");
                Console.WriteLine($"Nome do Produto: {Nome}");
                Console.WriteLine($"Quantidade no estoque: {QuantidadeEstoque}");
                Console.WriteLine($"valor do produto: R$ {Preco}");
                calcularValorDoEstoque();
                Console.WriteLine($"Código do produto: ID {CodigoProduto}");
                Console.WriteLine($"valor do produto com desconto: R$ {AplicarDesconto(10.00m):f2}");            
                Console.WriteLine("------------------------");

                }

                }


}

    
