using fundamentos_csharp_TP3.Exercicios;

namespace fundamentos_csharp_TP3
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;

            while (continuar)
            {
                Console.Clear();
                ExibirMenu();

                Console.Write("Escolha uma opção: ");
                string opcao = Console.ReadLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            Exercicio01.Executar();
                            break;
                        case "2":
                            Exercicio02.Executar();
                            break;
                        case "3":
                            Exercicio03.Executar();
                            break;
                        case "4":
                            Exercicio04.Executar();
                            break;
                        case "5":
                            Exercicio05.Executar();
                            break;
                        case "6":
                            Exercicio06.Executar();
                            break;
                        case "7":
                            Exercicio07.Executar();
                            break;
                        case "8":
                            Exercicio08.Executar();
                            break;
                        case "9":
                            Exercicio09.Executar();
                            break;
                        case "10":
                            Exercicio10.Executar();
                            break;
                        case "11":
                            Exercicio11.Executar();
                            break;
                        case "12":
                            Exercicio12.Executar();
                            break;
                        case "0":
                            continuar = false;
                            Console.Clear();
                            Console.WriteLine("Programa encerrado.");
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void ExibirMenu()
        {
            Console.WriteLine("1 - Conceitos de Classe, Objeto, Campos e Metodos");
            Console.WriteLine("2 - Criando a Classe Ingresso");
            Console.WriteLine("3 - Metodos Basicos da Classe Ingresso");
            Console.WriteLine("4 - Testando a Classe Ingresso");
            Console.WriteLine("5 - Criando Getters e Setters");
            Console.WriteLine("6 - Adicionando Construtores");
            Console.WriteLine("7 - Modelando uma Matricula");
            Console.WriteLine("8 - Criando Metodos na Classe de Matricula");
            Console.WriteLine("9 - Testando a Classe de Matricula");
            Console.WriteLine("10 - Definindo Classes de Formas Geometricas");
            Console.WriteLine("11 - Criando Metodos de Calculo");
            Console.WriteLine("12 - Testando as Classes de Figuras");
            Console.WriteLine("0 - Sair");
        }
    }
}