using System;

namespace fundamentos_csharp_TP3.Exercicios
{
    public class Exercicio10
    {
        public static void Executar()
        {
            Console.Clear();
            Console.WriteLine("EXERCÍCIO 10: Definindo Classes de Formas Geometricas");
            Console.WriteLine();
            Console.WriteLine("=== CLASSES CRIADAS ===");
            Console.WriteLine();
            Console.WriteLine("1. Classe Circulo");
            Console.WriteLine("   - Atributo: Raio (double)");
            Console.WriteLine();
            Console.WriteLine("2. Classe Esfera");
            Console.WriteLine("   - Atributo: Raio (double)");
            Console.WriteLine();

            Console.WriteLine("=== IMPORTÂNCIA DO ATRIBUTO RAIO ===");
            Console.WriteLine();
            Console.WriteLine("Para o CIRCULO:");
            Console.WriteLine("O raio é fundamental pois define o tamanho do circulo.");
            Console.WriteLine("A partir do raio, é possivel calcular:");
            Console.WriteLine("- Area: PI * raio²");
            Console.WriteLine("- Perimetro: 2 * PI * raio");
            Console.WriteLine();
            Console.WriteLine("Para a ESFERA:");
            Console.WriteLine("O raio é essencial pois determina o tamanho da esfera.");
            Console.WriteLine("A partir do raio, é possivel calcular:");
            Console.WriteLine("- Volume: (4/3) * PI * raio³");
            Console.WriteLine("- Area da superficie: 4 * PI * raio²");
            Console.WriteLine();

            Circulo circulo = new Circulo();
            circulo.Raio = 5.0;

            Esfera esfera = new Esfera();
            esfera.Raio = 3.0;

            Console.WriteLine("=== EXEMPLOS DE OBJETOS CRIADOS ===");
            Console.WriteLine($"Circulo com raio: {circulo.Raio} unidades");
            Console.WriteLine($"Esfera com raio: {esfera.Raio} unidades");
            Console.ReadKey();
        }
    }

    public class Circulo
    {
        public double Raio;
    }

    public class Esfera
    {
        public double Raio;
    }
}