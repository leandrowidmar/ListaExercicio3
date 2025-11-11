using System;

namespace Exercicio2
{
    class program
    {
        static void main(string[] args)
        {

            //properties:

            // numeroconta(string, somente leitura)
            // titular(string)
            // saldo(decimal, somente leitura pública)

            //métodos:

            //sacar(decimal valor) - remove do saldo(validar saldo suficiente)
            //transferir(contabancaria destino, decimal valor) - transfere entre contas
            //exibirextrato() - mostra informações da conta

            //validações:

            //não permitir saldo negativo

            //não permitir depósito / saque de valores <= 0

        }
    }

    public class ContaBancaria
    {
        string numeroConta { get; set; }
        string titular { get; set; }
        decimal saldo { get; set; }

        public ContaBancaria(string numeroConta, string titular, decimal saldo)
        {
            this.numeroConta = numeroConta;
            this.titular = titular;
            this.saldo = saldo;
        }

       

        public void Depositar(decimal valorDeposito, string numeroConta)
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

        public void Sacar(decimal valorSaque, string numeroConta)
        {
            if (valorSaque <= 0)
            {
                saldo += valorSaque;
            }

            else 
            {
                Console.WriteLine("Valor de saque inválido. O valor deve ser positivo.");
            }

            if (valor >= valorSaque)
            {
                saldo -= valorSaque;
                Console.WriteLine($"Saque de {valorSaque} realizado com sucesso.");
            }
            if ()
            {

            }


        }

        //transferir(contabancaria destino, decimal valor) - transfere entre contas
        public void Transferir(ContaBancaria contaDestino, decimal valorTransferencia)
        {
            if (valorTransferencia > 0)
            {
                saldo -= valorTransferencia;
            }

            else
            {
                Console.WriteLine($"Transferencia inválida, valor menor que 0!!!");
            }

            if()
            {

            }

        }

        public void ExibirExtrato()
        {

        }



    }
}
