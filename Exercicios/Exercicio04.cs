using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio04
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 04: Testando a Classe Ingresso");
            Console.WriteLine();

            IngressoTeste ingresso = new IngressoTeste();

            ingresso.nomeDoShow = "Show Teste";
            ingresso.preco = 120.00;
            ingresso.quantidadeDisponivel = 300;

            Console.WriteLine("=== DADOS INICIAIS DO INGRESSO ===");
            ingresso.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== APLICANDO PROMOCAO ===");
            Console.WriteLine("Alterando preço de R$ 120,00 para R$ 100,00");
            ingresso.AlterarPreco(100.00);
            ingresso.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== ATUALIZANDO ESTOQUE ===");
            Console.WriteLine("Vendidos 50 ingressos. Nova quantidade: 250");
            ingresso.AlterarQuantidade(250);
            ingresso.ExibirInformacoes();
            Console.WriteLine();
            Console.ReadKey();
        }
    }

    public class IngressoTeste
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
            Console.WriteLine($"Quantidade disponivel: {quantidadeDisponivel} unidades");
        }
    }
}