using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio12
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 12: Testando as Classes de Figuras");
            Console.WriteLine();

            CirculoTeste circulo = new CirculoTeste();
            circulo.Raio = 3.0;

            Console.WriteLine("=== TESTE DO CIRCULO ===");
            Console.WriteLine($"Raio definido: {circulo.Raio}");
            double area = circulo.CalcularArea();
            Console.WriteLine($"Area calculada: {area:F2} unidades quadradas");
            Console.WriteLine();

            EsferaTeste esfera = new EsferaTeste();
            esfera.Raio = 5.0;

            Console.WriteLine("=== TESTE DA ESFERA ===");
            Console.WriteLine($"Raio definido: {esfera.Raio}");
            double volume = esfera.CalcularVolume();
            Console.WriteLine($"Volume calculado: {volume:F2} unidades cubicas");
            Console.WriteLine();

            Console.WriteLine("=== TESTE COM VALORES DIFERENTES ===");
            Console.WriteLine();

            circulo.Raio = 7.5;
            Console.WriteLine($"Circulo com raio {circulo.Raio}:");
            Console.WriteLine($"Area = {circulo.CalcularArea():F2}");
            Console.WriteLine();

            esfera.Raio = 2.5;
            Console.WriteLine($"Esfera com raio {esfera.Raio}:");
            Console.WriteLine($"Volume = {esfera.CalcularVolume():F2}");
            Console.ReadKey();
        }
    }

    public class CirculoTeste
    {
        public double Raio;

        public double CalcularArea()
        {
            return Math.PI * (Raio * Raio);
        }
    }

    public class EsferaTeste
    {
        public double Raio;

        public double CalcularVolume()
        {
            return (4.0 / 3.0) * Math.PI * (Raio * Raio * Raio);
        }
    }
}