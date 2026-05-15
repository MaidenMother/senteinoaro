using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SenteiNoAro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            while (opcao != 5)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine(@"
░██████╗███████╗███╗░░██╗████████╗███████╗██╗  ███╗░░██╗░█████╗░  ░█████╗░██████╗░░█████╗░
██╔════╝██╔════╝████╗░██║╚══██╔══╝██╔════╝██║  ████╗░██║██╔══██╗  ██╔══██╗██╔══██╗██╔══██╗
╚█████╗░█████╗░░██╔██╗██║░░░██║░░░█████╗░░██║  ██╔██╗██║██║░░██║  ███████║██████╔╝██║░░██║
░╚═══██╗██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░██║  ██║╚████║██║░░██║  ██╔══██║██╔══██╗██║░░██║
██████╔╝███████╗██║░╚███║░░░██║░░░███████╗██║  ██║░╚███║╚█████╔╝  ██║░░██║██║░░██║╚█████╔╝
╚═════╝░╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝╚═╝  ╚═╝░░╚══╝░╚════╝░  ╚═╝░░╚═╝╚═╝░░╚═╝░╚════╝░");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n 1 - Cadastro de Produtos");//chuteiras, bolas, camisetas, shorts, caneleira e valores
                Console.WriteLine("\n 2 - Cadastro de Clientes");//Nome, CPF, borndate, addres, phonenumber
                Console.WriteLine("\n 3 - Cadastro de Fornecedores");//Nome da empresa, CNPJ e telefone de contato.
                Console.WriteLine("\n 4 - Cadastro de Funcionários");//Nome, Renda salarial(ex:R$2000,00), data nascimento, endereço, phone e o cargo.
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("\n 5 - Sair");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine("\n \n Digite a opção escolhida: ");
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Red;
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        cadprod();
                        break;
                    case 2:
                        cadcli();
                        break;
                    case 3:
                        cadfor();
                        break;
                    case 4:
                        cadfun();
                        break;
                    case 5:
                        sair();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Opção Inválida. Digite outro dígito.");
                        Console.ResetColor();
                        break;

                }

            }
        }



        static void cadprod()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██████╗░██████╗░░█████╗░██████╗░██╗░░░██╗████████╗░█████╗░░██████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██║░░░██║╚══██╔══╝██╔══██╗██╔════╝
██████╔╝██████╔╝██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║╚█████╗░
██╔═══╝░██╔══██╗██║░░██║██║░░██║██║░░░██║░░░██║░░░██║░░██║░╚═══██╗
██║░░░░░██║░░██║╚█████╔╝██████╔╝╚██████╔╝░░░██║░░░╚█████╔╝██████╔╝
╚═╝░░░░░╚═╝░░╚═╝░╚════╝░╚═════╝░░╚═════╝░░░░╚═╝░░░░╚════╝░╚═════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine("\n\n Quais modelos de chuteira tem no estoque? ");
            int qtdchut = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdchut; i++)
            {
                Console.WriteLine($"{i}º modelo de chuteira: ");
                string tipochut = Console.ReadLine();
                Console.WriteLine("Qual o valor da peça? R$");
                int prech = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n \nQuais tipos de bolas tem no estoque? ");
            int qtdbolas = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdbolas; i++)
            {
                Console.WriteLine($"{i}º modelo de bola: ");
                string tipobola = Console.ReadLine();
                Console.WriteLine("Qual o valor da peça? R$");
                int prebo = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("\n\nQuantos modelos de camisetas de times que tem no estoque?");
            int qtdcam = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdcam; i++)
            {
                Console.WriteLine($"{i}º time: ");
                string timecam = Console.ReadLine();
                Console.WriteLine("Qual o valor da peça? R$");
                int precam = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n\n Quantos modelos de shorts de times que tem no estoque?");
            int qtdsh = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdcam; i++)
            {
                Console.WriteLine($"{i}º time: ");
                string shstile = Console.ReadLine();
                Console.WriteLine("Qual o valor da peça? R$");
                int presh = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\n\n Quais modelos de canaleira tem no estoque? ");
            int qtdcan = int.Parse(Console.ReadLine());
            for (int i = 1; i <= qtdcan; i++)
            {
                Console.WriteLine($"\n\n{i}º modelo de canaleira: ");
                string tipocan = Console.ReadLine();
                Console.WriteLine("Qual o valor da peça? R$");
                int precan = int.Parse(Console.ReadLine());
            }


        }
        static void cadcli()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░█████╗░██╗░░░░░██╗███████╗███╗░░██╗████████╗███████╗░██████╗
██╔══██╗██║░░░░░██║██╔════╝████╗░██║╚══██╔══╝██╔════╝██╔════╝
██║░░╚═╝██║░░░░░██║█████╗░░██╔██╗██║░░░██║░░░█████╗░░╚█████╗░
██║░░██╗██║░░░░░██║██╔══╝░░██║╚████║░░░██║░░░██╔══╝░░░╚═══██╗
╚█████╔╝███████╗██║███████╗██║░╚███║░░░██║░░░███████╗██████╔╝
░╚════╝░╚══════╝╚═╝╚══════╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝╚═════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n\nNome: ");
                string nome = Console.ReadLine();
                Console.WriteLine("\nData de nascimento: ");
                string data = Console.ReadLine();
                Console.WriteLine("\nCPF: ");
                string cpf = Console.ReadLine();
                Console.WriteLine("\nEndereço: ");
                string ende = Console.ReadLine();
                Console.WriteLine("\nTelefone: ");
                long numtel = long.Parse(Console.ReadLine());

        }

        static void cadfor()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

███████╗░█████╗░██████╗░███╗░░██╗███████╗░█████╗░███████╗██████╗░░█████╗░██████╗░███████╗░██████╗
██╔════╝██╔══██╗██╔══██╗████╗░██║██╔════╝██╔══██╗██╔════╝██╔══██╗██╔══██╗██╔══██╗██╔════╝██╔════╝
█████╗░░██║░░██║██████╔╝██╔██╗██║█████╗░░██║░░╚═╝█████╗░░██║░░██║██║░░██║██████╔╝█████╗░░╚█████╗░
██╔══╝░░██║░░██║██╔══██╗██║╚████║██╔══╝░░██║░░██╗██╔══╝░░██║░░██║██║░░██║██╔══██╗██╔══╝░░░╚═══██╗
██║░░░░░╚█████╔╝██║░░██║██║░╚███║███████╗╚█████╔╝███████╗██████╔╝╚█████╔╝██║░░██║███████╗██████╔╝
╚═╝░░░░░░╚════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚══════╝░╚════╝░╚══════╝╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚═════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\nQuantas marcas são suas fornecedoras? ");
            int forn = int.Parse(Console.ReadLine());
            for (int i = 1; i <= forn; i++)
            {
                Console.WriteLine($"\n\nNome da {i}ª marca: ");
                string nomar = Console.ReadLine();
                Console.WriteLine("\nCNPJ da fornecedora: ");
                string cnpj = Console.ReadLine();
                Console.WriteLine("\nTelefone da fornecedora: ");
                long phofor = long.Parse(Console.ReadLine());
            }

        }

        static void cadfun()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

███████╗██╗░░░██╗███╗░░██╗░█████╗░██╗░█████╗░███╗░░██╗░█████╗░██████╗░██╗░█████╗░░██████╗
██╔════╝██║░░░██║████╗░██║██╔══██╗██║██╔══██╗████╗░██║██╔══██╗██╔══██╗██║██╔══██╗██╔════╝
█████╗░░██║░░░██║██╔██╗██║██║░░╚═╝██║██║░░██║██╔██╗██║███████║██████╔╝██║██║░░██║╚█████╗░
██╔══╝░░██║░░░██║██║╚████║██║░░██╗██║██║░░██║██║╚████║██╔══██║██╔══██╗██║██║░░██║░╚═══██╗
██║░░░░░╚██████╔╝██║░╚███║╚█████╔╝██║╚█████╔╝██║░╚███║██║░░██║██║░░██║██║╚█████╔╝██████╔╝
╚═╝░░░░░░╚═════╝░╚═╝░░╚══╝░╚════╝░╚═╝░╚════╝░╚═╝░░╚══╝╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░╚════╝░╚═════╝░");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n\n Nome do(a) colaborador(a):");
            string nomecol = Console.ReadLine();
            Console.WriteLine("\nRenda salarial: ");
            string renda = Console.ReadLine();
            Console.WriteLine("\nData de nascimento: ");
            string borndate = Console.ReadLine();
            Console.WriteLine("Endereço: ");
            string addres = Console.ReadLine();
            Console.WriteLine("Telefone: ");
            string number = Console.ReadLine();
            Console.WriteLine("Cargo: ");
            string cargo = Console.ReadLine();



        }

        static void sair()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine(@"
███████╗██╗███╗░░░███╗  ██████╗░███████╗
██╔════╝██║████╗░████║  ██╔══██╗██╔════╝
█████╗░░██║██╔████╔██║  ██║░░██║█████╗░░
██╔══╝░░██║██║╚██╔╝██║  ██║░░██║██╔══╝░░
██║░░░░░██║██║░╚═╝░██║  ██████╔╝███████╗
╚═╝░░░░░╚═╝╚═╝░░░░░╚═╝  ╚═════╝░╚══════╝

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░░░░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗░░░
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║░░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║██╗
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝╚█║
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░░╚╝

░█████╗░██████╗░██████╗░██╗░██████╗░░█████╗░██████╗░░█████╗░  ██████╗░███████╗██╗░░░░░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██║██╔════╝░██╔══██╗██╔══██╗██╔══██╗  ██╔══██╗██╔════╝██║░░░░░██╔══██╗
██║░░██║██████╦╝██████╔╝██║██║░░██╗░███████║██║░░██║██║░░██║  ██████╔╝█████╗░░██║░░░░░██║░░██║
██║░░██║██╔══██╗██╔══██╗██║██║░░╚██╗██╔══██║██║░░██║██║░░██║  ██╔═══╝░██╔══╝░░██║░░░░░██║░░██║
╚█████╔╝██████╦╝██║░░██║██║╚██████╔╝██║░░██║██████╔╝╚█████╔╝  ██║░░░░░███████╗███████╗╚█████╔╝
░╚════╝░╚═════╝░╚═╝░░╚═╝╚═╝░╚═════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░  ╚═╝░░░░░╚══════╝╚══════╝░╚════╝░

░██████╗███████╗██╗░░░██╗  ████████╗███████╗███╗░░░███╗██████╗░░█████╗░██╗
██╔════╝██╔════╝██║░░░██║  ╚══██╔══╝██╔════╝████╗░████║██╔══██╗██╔══██╗██║
╚█████╗░█████╗░░██║░░░██║  ░░░██║░░░█████╗░░██╔████╔██║██████╔╝██║░░██║██║
░╚═══██╗██╔══╝░░██║░░░██║  ░░░██║░░░██╔══╝░░██║╚██╔╝██║██╔═══╝░██║░░██║╚═╝
██████╔╝███████╗╚██████╔╝  ░░░██║░░░███████╗██║░╚═╝░██║██║░░░░░╚█████╔╝██╗
╚═════╝░╚══════╝░╚═════╝░  ░░░╚═╝░░░╚══════╝╚═╝░░░░░╚═╝╚═╝░░░░░░╚════╝░╚═╝");
            Console.ResetColor();

        }



    }
}
