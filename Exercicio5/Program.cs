using System.Net.Http.Headers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Bem-vindo ao Sistema Acadêmico ---");
            Console.Write("Digite o nome do aluno: ");
            string nome = Console.ReadLine();

           
            // Criamos o objeto AlUNO UMA ÚNICA VEZ
            Aluno aluno = new Aluno(nome);

            Console.WriteLine($"\nAluno cadastrado! Matrícula gerada: {aluno.Matricula}");
            Console.WriteLine("Pressione Enter para ir ao menu...");
            Console.ReadLine(); Console.ReadLine();

            // --- PASSO 2: O Loop Principal ---
            bool executando = true;
            while (executando)
            {
                // --- PASSO 3: Mostrar Opções ---
                Console.Clear(); // Limpa a tela para o menu ficar sempre no topo
                Console.WriteLine($"--- Menu do Aluno: {aluno.Nome} ---");
                Console.WriteLine("1. Lançar/Alterar Nota");
                Console.WriteLine("2. Exibir Boletim");
                Console.WriteLine("0. Sair do Sistema");
                Console.Write("\nEscolha uma opção: ");

                // --- PASSO 4: Ler a Escolha ---
                string opcao = Console.ReadLine();

                // --- PASSO 5: Agir com um 'switch' ---
                switch (opcao)
                {
                    case "1":
                        // Chamamos nossa função auxiliar
                        LancarNota(aluno);
                        break;
                    case "2":
                        // O método ExibirBoletim já faz o Console.WriteLine
                        aluno.ExibirBoletim();
                        Console.WriteLine("\nPressione Enter para voltar ao menu...");
                        Console.ReadLine();
                        break;
                    case "0":
                        executando = false; // Isso vai quebrar o loop 'while'
                        break;
                    default:
                        Console.WriteLine("Opção inválida! Pressione Enter para tentar novamente.");
                        Console.ReadLine();
                        break;
                }
            }

            Console.WriteLine("Sistema encerrado. Obrigado!");
        }

        // --- PASSO 6: Funções Auxiliares ---
        // Nota: 'static' porque estamos chamando de dentro do 'Main' (que é static)

        /// <summary>
        /// Método auxiliar para pedir ao usuário qual nota e qual valor ele quer alterar.
        /// </summary>
        private static void LancarNota(Aluno aluno)
        {
            Console.Clear();
            Console.WriteLine("--- Lançamento de Notas ---");

            // 1. Perguntar QUAL nota
            Console.Write("Qual nota deseja alterar (1, 2 ou 3)? ");

            // int.TryParse é mais seguro que int.Parse, pois não quebra o programa
            if (int.TryParse(Console.ReadLine(), out int numeroNota))
            {
                // 2. Perguntar O VALOR da nota
                Console.Write($"Digite o valor para a Nota {numeroNota}: ");

                // decimal.TryParse é essencial aqui
                if (decimal.TryParse(Console.ReadLine(), out decimal novoValor))
                {
                    // 3. Chamar o método do OBJETO
                    // A classe Aluno é quem faz a validação (0-10)
                    aluno.AlterarNota(numeroNota, novoValor);
                }
                else
                {
                    Console.WriteLine("Valor inválido. Deve ser um número (ex: 8.5).");
                }
            }
            else
            {
                Console.WriteLine("Número da nota inválido. Deve ser 1, 2 ou 3.");
            }

            Console.WriteLine("\nPressione Enter para voltar ao menu...");
            Console.ReadLine();
        }
    }


}
   
        public class Aluno
        {

            private static Random _randomGenerator = new Random();

            public string Nome { get; set; }
            public string Matricula { get; set; }

            private decimal _nota1;
            private decimal _nota2;
            private decimal _nota3;

        public decimal Nota1 { get { return _nota1; } private set { _nota1 = value; } }
            public decimal Nota2 { get { return _nota2; } private set { _nota2 = value; } }
            public decimal Nota3 { get { return _nota3; } private set { _nota3 = value; } }
        public decimal Media {
            get
            {
                return (Nota1 + Nota2 + Nota3) / 3;
            }
        }
        
        public string Situacao
        {
            get
            {
                if (Media >= 7) return "Aprovado";
                if (Media > 5) return "Recuperação";
                return "Reprovado";
            }
        }


        public Aluno(string nome)
            {
            this.Nome = nome;
        int numeroAleatorio = _randomGenerator.Next(1000, 9999); // Gera um número entre 1000 e 9998

        // Acessamos a propriedade "Matricula" (que só pode ser definida no construtor)
        this.Matricula = $"-{numeroAleatorio}";
    }


    public void AlterarNota(int numeroNota, decimal novoValor)
    {
        if (novoValor < 0 || novoValor > 10)
        {
            Console.WriteLine($"Erro: A nota {novoValor} é inválida! Deve ser entre 0 e 10.");
            return;
        }

        switch (numeroNota)
        {
            case 1:
                _nota1 = novoValor;
                Console.WriteLine("Nota 1 alterada com sucesso!");
                break;
            case 2:
                _nota2 = novoValor;
                Console.WriteLine("Nota 2 alterada com sucesso!");
                break;
            case 3:
                _nota3 = novoValor;
                Console.WriteLine("Nota 3 alterada com sucesso!");
                break;
            default:
                Console.WriteLine("Erro: Nota inválida (use 1, 2 ou 3).");
                break;
        }
    }
    public void ExibirBoletim()
        {
            Console.WriteLine("--- BOLETIM ---");
            Console.WriteLine($"Aluno: {Nome} | Matrícula: {Matricula}");
            Console.WriteLine($"Notas: {Nota1:F1} | {Nota2:F1} | {Nota3:F1}");
            Console.WriteLine($"Média Final: {Media:F2}");
            Console.WriteLine($"Situação: {Situacao}");
            Console.WriteLine("---------------");
        }
    }

    