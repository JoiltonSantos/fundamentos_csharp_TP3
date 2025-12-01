using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio06
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 06: Adicionando Construtores a Classe Ingresso");
            Console.WriteLine();

            Console.WriteLine("=== CRIANDO INGRESSO COM CONSTRUTOR ===");
            IngressoComConstrutor ingresso1 = new IngressoComConstrutor("Show Teste", 150.00, 400);

            Console.WriteLine("Ingresso criado com sucesso!");
            Console.WriteLine();
            ingresso1.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== CRIANDO OUTRO INGRESSO ===");
            IngressoComConstrutor ingresso2 = new IngressoComConstrutor("Show Teste", 200.00, 1000);
            ingresso2.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== JUSTIFICATIVA DO USO DE CONSTRUTORES ===");
            Console.WriteLine();
            Console.WriteLine("Vantagens do construtor:");
            Console.WriteLine("1. Inicialização completa em uma única linha de código");
            Console.WriteLine("2. Garante que o objeto seja criado com todos os dados necessários");
            Console.WriteLine("3. Reduz chances de erro (esquecer de inicializar algum atributo)");
            Console.WriteLine("4. Código mais limpo e legivel");
            Console.WriteLine();
            Console.WriteLine("Sem construtor seria necessário:");
            Console.WriteLine("  Ingresso ing = new Ingresso();");
            Console.WriteLine("  ing.SetNomeDoShow(\"Show\");");
            Console.WriteLine("  ing.SetPreco(150.00);");
            Console.WriteLine("  ing.SetQuantidadeDisponivel(400);");
            Console.WriteLine();
            Console.WriteLine("Com construtor:");
            Console.WriteLine("  Ingresso ing = new Ingresso(\"Show\", 150.00, 400);");
            Console.ReadKey();
        }
    }

    public class IngressoComConstrutor
    {
        private string nomeDoShow;
        private double preco;
        private int quantidadeDisponivel;

        public IngressoComConstrutor(string nomeDoShow, double preco, int quantidadeDisponivel)
        {
            this.nomeDoShow = nomeDoShow;
            this.preco = preco;
            this.quantidadeDisponivel = quantidadeDisponivel;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Show: {nomeDoShow}");
            Console.WriteLine($"Preço: R$ {preco:F2}");
            Console.WriteLine($"Quantidade disponível: {quantidadeDisponivel} unidades");
        }

        public string GetNomeDoShow()
        {
            return nomeDoShow;
        }

        public double GetPreco()
        {
            return preco;
        }

        public int GetQuantidadeDisponivel()
        {
            return quantidadeDisponivel;
        }
    }
}