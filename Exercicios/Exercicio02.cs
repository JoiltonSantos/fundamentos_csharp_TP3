namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio02
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 02: Criando a Classe Ingresso");
            Console.WriteLine();
            Console.WriteLine("Atributos da classe:");
            Console.WriteLine("- nomeDoShow (string): Identifica qual show o ingresso se refere");
            Console.WriteLine("- preco (double): Define o valor do ingresso");
            Console.WriteLine("- quantidadeDisponivel (int): Controla o estoque de ingressos disponíveis");
            Console.WriteLine();
            Console.WriteLine("Importância de cada atributo:");
            Console.WriteLine();
            Console.WriteLine("nomeDoShow: Essencial para identificar para qual evento o ingresso é valido, evitando confusões em sistemas com multiplos shows.");
            Console.WriteLine();
            Console.WriteLine("preço: Para calculo de receita, emissão de nota fiscal e informação ao cliente sobre o valor a pagar.");
            Console.WriteLine();
            Console.WriteLine("quantidadeDisponivel: Controla o estoque e evita venda excessiva de ingressos acima da capacidade do evento.");
            Console.WriteLine();

            Ingresso ingresso = new Ingresso();
            ingresso.nomeDoShow = "Show Teste";
            ingresso.preco = 150.00;
            ingresso.quantidadeDisponivel = 500;

            Console.WriteLine("=== EXEMPLO DE INGRESSO CRIADO ===");
            Console.WriteLine($"Show: {ingresso.nomeDoShow}");
            Console.WriteLine($"Preço: R$ {ingresso.preco:F2}");
            Console.WriteLine($"Quantidade disponivel: {ingresso.quantidadeDisponivel}");
            Console.ReadKey();
        }
    }

    public class Ingresso
    {
        public string nomeDoShow;
        public double preco;
        public int quantidadeDisponivel;
    }
}