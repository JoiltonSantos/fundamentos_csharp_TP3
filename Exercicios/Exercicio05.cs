using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio05
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 05: Criando Metodos de Propriedade (Getters e Setters)");
            Console.WriteLine();

            IngressoGetSet ingresso = new IngressoGetSet();

            Console.WriteLine("=== USANDO SETTERS PARA DEFINIR VALORES ===");
            ingresso.SetNomeDoShow("Show Teste");
            ingresso.SetPreco(80.00);
            ingresso.SetQuantidadeDisponivel(500);
            Console.WriteLine("Valores definidos com sucesso!");
            Console.WriteLine();

            Console.WriteLine("=== USANDO GETTERS PARA LER VALORES ===");
            Console.WriteLine($"Nome do Show: {ingresso.GetNomeDoShow()}");
            Console.WriteLine($"Preço: R$ {ingresso.GetPreco():F2}");
            Console.WriteLine($"Quantidade Disponivel: {ingresso.GetQuantidadeDisponivel()}");
            Console.WriteLine();

            Console.WriteLine("=== ATUALIZANDO PREÇO COM SETTER ===");
            Console.WriteLine("Preço anterior: R$ " + ingresso.GetPreco().ToString("F2"));
            ingresso.SetPreco(90.00);
            Console.WriteLine("Preço atualizado: R$ " + ingresso.GetPreco().ToString("F2"));
            Console.WriteLine();

            Console.WriteLine("=== UTILIDADE DOS GETTERS E SETTERS ===");
            Console.WriteLine("- Permitem controlar o acesso aos atributos");
            Console.WriteLine("- Possibilitam validação de dados antes de alterar");
            Console.WriteLine("- Facilitam manutenção do codigo");
            Console.WriteLine("- Protegem a integridade dos dados da classe");
            Console.ReadKey();
        }
    }

    public class IngressoGetSet
    {
        private string nomeDoShow;
        private double preco;
        private int quantidadeDisponivel;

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

        public void SetNomeDoShow(string novoNome)
        {
            nomeDoShow = novoNome;
        }

        public void SetPreco(double novoPreco)
        {
            preco = novoPreco;
        }

        public void SetQuantidadeDisponivel(int novaQtd)
        {
            quantidadeDisponivel = novaQtd;
        }
    }
}