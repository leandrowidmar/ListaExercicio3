using System;
using System.Drawing;

namespace Exercicio2Completo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- 🏦 Bem-vindo ao Banco Digital ---");

            // Criando conta
            ContaBancaria contaLeandro = new ContaBancaria("1001", "Leandro", 500);
            ContaBancaria contaWidmar = new ContaBancaria("1002", "Widmar", 1000);

            Console.WriteLine("\n=== Contas Criadas ===");
            contaLeandro.ExibirExtrato();
            contaWidmar.ExibirExtrato();

            //DEPÓSITO
            Console.WriteLine("=== Testando Depósito (João +R$ 200) ===");
            contaLeandro.Depositar(200);
            contaLeandro.ExibirExtrato();

            // SAQUE VÁLIDO
            Console.WriteLine("=== Testando Saque (Maria -R$ 100) ===");
            contaWidmar.Sacar(100);
            contaWidmar.ExibirExtrato();

            // SAQUES INVÁLIDOS
            Console.WriteLine("=== Testando Saques Inválidos (Maria) ===");
            contaWidmar.Sacar(-50); // Teste de valor negativo
            contaWidmar.Sacar(50000); // Teste de saldo insuficiente
            contaWidmar.ExibirExtrato(); // Saldo deve continuar o mesmo

            // TRANSFERÊNCIA VÁLIDA
            Console.WriteLine("=== Testando Transferência (Maria -> João, R$ 300) ===");
            contaWidmar.Transferir(contaLeandro, 300);

            Console.WriteLine("\n=== Saldos Pós-Transferência ===");
            contaWidmar.ExibirExtrato();
            contaLeandro.ExibirExtrato();

            // TRANSFERÊNCIA INVÁLIDA
            Console.WriteLine("=== Testando Transferência Inválida (João -> Maria, R$ 9999) ===");
            contaLeandro.Transferir(contaWidmar, 9999); // Saldo insuficiente

            Console.WriteLine("\n=== Saldos Finais ===");
            contaLeandro.ExibirExtrato();
            contaWidmar.ExibirExtrato();

            // Pausa o console para vermos o resultado
            Console.WriteLine("Pressione Enter para sair...");
            Console.ReadLine();

        }
    }

    public class ContaBancaria
    {
        public string numeroConta { get; private set; }
        public string titular { get; set; }
        public decimal saldo { get; private set; }

        public ContaBancaria(string numeroConta, string titular, decimal saldo)
        {
            this.numeroConta = numeroConta;
            this.titular = titular;
            this.saldo = saldo;
        }

        public void Depositar(decimal valorDeposito)
        {
            if (valorDeposito > 0)
            {
                saldo += valorDeposito;
            }
            else
            {
                Console.WriteLine("Valor de deposito inválido, conta não encontrada!");
            }


        }

        public void Sacar(decimal valorSaque)
        {
            if (valorSaque <= 0)
            {         
                Console.WriteLine("Valor de saque inválido. O valor deve ser positivo.");
                return;
            }


            if (valorSaque > saldo)
            {
                Console.WriteLine($"Saldo insuficiente. Você tentou sacar R$ {valorSaque} mas só tem R$ {saldo}.");
                return;
           
            }
            saldo -= valorSaque;           
            Console.WriteLine("Seu saldo é menor que o saldo, tente um valor menor!");           
        }

        //transferir(contabancaria destino, decimal valor) - transfere entre contas
        public void Transferir(ContaBancaria contaDestino, decimal valorTransferencia)
        {
            if (valorTransferencia <= 0)
            {
                Console.WriteLine("Valor de transferência inválido. O valor deve ser positivo.");
                return; 
            }

            if (valorTransferencia > this.saldo)
            {
                Console.WriteLine($"Saldo insuficiente. Você tentou transferir R$ {valorTransferencia} mas só tem R$ {this.saldo}.");
                return; 
            }

            if (contaDestino == null)
            {
                Console.WriteLine("Conta de destino inválida (null). Operação cancelada.");
                return;
            }
            if (this == contaDestino)
            {
                Console.WriteLine("Não é possível transferir para a mesma conta.");
                return;
            }
            this.saldo -= valorTransferencia;

            Console.WriteLine($"Transferência de R$ {valorTransferencia} para {contaDestino.titular} realizada com sucesso.");
            Console.WriteLine($"Seu novo saldo: R$ {this.saldo}");


        }

        public void ExibirExtrato()
        {
            Console.WriteLine("--- Extrato da Conta ---");
            Console.WriteLine($"Conta: {numeroConta}");
            Console.WriteLine($"Titular: {titular}");
            Console.WriteLine($"Saldo: R$ {saldo}");
            Console.WriteLine("------------------------");
        }

    }
}