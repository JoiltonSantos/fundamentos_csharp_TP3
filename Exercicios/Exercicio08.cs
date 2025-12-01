using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio08
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 08: Criando Métodos na Classe de Matricula");
            Console.WriteLine();

            MatriculaComMetodos matricula = new MatriculaComMetodos();
            matricula.NomeDoAluno = "Pedro Oliveira";
            matricula.Curso = "Engenharia de Software";
            matricula.NumeroMatricula = 202401500;
            matricula.Situacao = "Ativa";
            matricula.DataInicial = "15/02/2024";

            Console.WriteLine("=== ESTADO INICIAL DA MATRICULA ===");
            matricula.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== TRANCANDO MATRICULA ===");
            matricula.Trancar();
            Console.WriteLine("Matricula trancada!");
            matricula.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== REATIVANDO MATRICULA ===");
            matricula.Reativar();
            Console.WriteLine("Matricula reativada!");
            matricula.ExibirInformacoes();
            Console.ReadKey();
        }
    }

    public class MatriculaComMetodos
    {
        public string NomeDoAluno;
        public string Curso;
        public int NumeroMatricula;
        public string Situacao;
        public string DataInicial;

        public void Trancar()
        {
            Situacao = "Trancada";
        }

        public void Reativar()
        {
            Situacao = "Ativa";
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"Aluno: {NomeDoAluno}");
            Console.WriteLine($"Curso: {Curso}");
            Console.WriteLine($"Número de Matricula: {NumeroMatricula}");
            Console.WriteLine($"Situação: {Situacao}");
            Console.WriteLine($"Data de Inicio: {DataInicial}");
        }
    }
}