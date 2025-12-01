namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio01
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 01: Conceitos de Classe, Objeto, Campos e Metodos");
            Console.WriteLine();
            Console.WriteLine("=== EXPLICAÇÃO DOS CONCEITOS ===");
            Console.WriteLine();
            Console.WriteLine("CLASSE:");
            Console.WriteLine("É um modelo que define as características e comportamentos de um tipo de objeto. Funciona como uma 'receita' para criar objetos.");
            Console.WriteLine();
            Console.WriteLine("OBJETO:");
            Console.WriteLine("É uma instância de uma classe. Representa uma entidade concreta criada a partir do modelo definido pela classe.");
            Console.WriteLine();
            Console.WriteLine("ATRIBUTOS:");
            Console.WriteLine("São variáveis que armazenam os dados/estado de um objeto. Representam as caracteristicas do objeto.");
            Console.WriteLine();
            Console.WriteLine("MÉTODOS:");
            Console.WriteLine("São funções dentro de uma classe que definem os comportamentos e ações que um objeto pode realizar.");
            Console.WriteLine();
            Console.WriteLine("=== EXEMPLO PRÁTICO ===");
            Console.WriteLine();

            // Criando objeto da classe Pessoa
            Pessoa pessoa1 = new Pessoa();
            pessoa1.nome = "Joilton Ramalho dos Santos";
            pessoa1.idade = 26;

            pessoa1.ApresentarSe();
            Console.ReadKey();
        }
    }

    // Classe de exemplo: Pessoa
    public class Pessoa
    {
        // Atributos
        public string nome;
        public int idade;

        // Metodo que utiliza os atributos
        public void ApresentarSe()
        {
            Console.WriteLine($"Olá! Meu nome é {nome} e tenho {idade} anos.");
        }
    }
}