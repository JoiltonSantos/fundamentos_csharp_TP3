using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio11
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 11: Criando Métodos de Calculo");
            Console.WriteLine();

            CirculoComCalculo circulo = new CirculoComCalculo();
            circulo.Raio = 4.0;

            Console.WriteLine("=== CALCULO DE AREA DO CIRCULO ===");
            Console.WriteLine($"Raio do circulo: {circulo.Raio}");
            double areaCirculo = circulo.CalcularArea();
            Console.WriteLine($"Area: {areaCirculo:F2} unidades quadradas");
            Console.WriteLine($"Formula: PI * raio² = {Math.PI:F2} * {circulo.Raio}² = {areaCirculo:F2}");
            Console.WriteLine();

            EsferaComCalculo esfera = new EsferaComCalculo();
            esfera.Raio = 3.0;

            Console.WriteLine("=== CALCULO DE VOLUME DA ESFERA ===");
            Console.WriteLine($"Raio da esfera: {esfera.Raio}");
            double volumeEsfera = esfera.CalcularVolume();
            Console.WriteLine($"Volume: {volumeEsfera:F2} unidades cubicas");
            Console.WriteLine($"Formula: (4/3) * PI * raio³ = {volumeEsfera:F2}");
            Console.ReadKey();
        }
    }

    public class CirculoComCalculo
    {
        public double Raio;

        public double CalcularArea()
        {
            return Math.PI * (Raio * Raio);
        }
    }

    public class EsferaComCalculo
    {
        public double Raio;

        public double CalcularVolume()
        {
            return (4.0 / 3.0) * Math.PI * (Raio * Raio * Raio);
        }
    }
}