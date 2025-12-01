using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio07
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 07: Modelando uma Matricula");
            Console.WriteLine();
            Console.WriteLine("Atributos:");
            Console.WriteLine("- NomeDoAluno (string): Identifica o estudante matriculado");
            Console.WriteLine("- Curso (string): Define qual curso o aluno esta cursando");
            Console.WriteLine("- NumeroMatricula (int): Identificador único da matricula");
            Console.WriteLine("- Situacao (string): Status atual da matricula (Ativa, Trancada, etc)");
            Console.WriteLine("- DataInicial (string): Registra quando a matricula foi iniciada");
            Console.WriteLine();

            Matricula matricula = new Matricula();
            matricula.NomeDoAluno = "Maria Santos";
            matricula.Curso = "Ciência da Computação";
            matricula.NumeroMatricula = 202401234;
            matricula.Situacao = "Ativa";
            matricula.DataInicial = "01/03/2024";

            Console.WriteLine("=== EXEMPLO DE MATRICULA CRIADA ===");
            Console.WriteLine($"Aluno: {matricula.NomeDoAluno}");
            Console.WriteLine($"Curso: {matricula.Curso}");
            Console.WriteLine($"Número de Matricula: {matricula.NumeroMatricula}");
            Console.WriteLine($"Situção: {matricula.Situacao}");
            Console.WriteLine($"Data de Inicio: {matricula.DataInicial}");
            Console.ReadKey();
        }
    }

    public class Matricula
    {
        public string NomeDoAluno;
        public string Curso;
        public int NumeroMatricula;
        public string Situacao;
        public string DataInicial;
    }
}