namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio09
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 09: Testando a Classe de Matricula");
            Console.WriteLine();

            MatriculaTeste matricula = new MatriculaTeste();
            matricula.NomeDoAluno = "Ana Carolina Silva";
            matricula.Curso = "Administracao";
            matricula.NumeroMatricula = 202402100;
            matricula.Situacao = "Ativa";
            matricula.DataInicial = "10/03/2024";

            Console.WriteLine("=== MATRICULA INICIAL ===");
            matricula.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== TRANCAR MATRICULA ===");
            Console.WriteLine("Situação antes: " + matricula.Situacao);
            matricula.Trancar();
            Console.WriteLine("Situação depois: " + matricula.Situacao);
            Console.WriteLine();
            matricula.ExibirInformacoes();
            Console.WriteLine();

            Console.WriteLine("=== REATIVAR MATRICULA ===");
            Console.WriteLine("Situação antes: " + matricula.Situacao);
            matricula.Reativar();
            Console.WriteLine("Situação depois: " + matricula.Situacao);
            Console.WriteLine();
            matricula.ExibirInformacoes();
            Console.WriteLine();
            Console.ReadKey();
        }
    }

    public class MatriculaTeste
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