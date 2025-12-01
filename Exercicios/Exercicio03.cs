namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio03
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 03: Métodos Básicos da Classe Ingresso");
            Console.WriteLine();

            IngressoComMetodos ingresso = new IngressoComMetodos();
            ingresso.nomeDoShow = "Show Teste";
            ingresso.preco = 200.00;
            ingresso.quantidadeDisponivel = 1000;

            Console.WriteLine("=== INGRESSO INICIAL ===");
            ingresso.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== ALTERANDO PRECO ===");
            Console.WriteLine("Novo preço: R$ 180,00");
            ingresso.AlterarPreco(180.00);
            ingresso.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== ALTERANDO QUANTIDADE ===");
            Console.WriteLine("Nova quantidade: 800");
            ingresso.AlterarQuantidade(800);
            ingresso.ExibirInformacoes();
            Console.ReadKey();
        }
    }

    public class IngressoComMetodos
    {
        public string nomeDoShow;
        public double preco;
        public int quantidadeDisponivel;

        public void AlterarPreco(double novoPreco)
        {
            preco = novoPreco;
        }

        public void AlterarQuantidade(int novaQuantidade)
        {
            quantidadeDisponivel = novaQuantidade;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Show: {nomeDoShow}");
            Console.WriteLine($"Preço: R$ {preco:F2}");
            Console.WriteLine($"Quantidade disponivel: {quantidadeDisponivel}");
        }
    }
}