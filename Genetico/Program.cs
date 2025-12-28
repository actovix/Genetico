using System.Text;

namespace Genetico;

class Program
{
    private static int a = 7;
    private static int b = -45;
    private static int c = -63;
    private static int d = 1;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Генетический алгоритм - Вариант 16");
        Console.WriteLine($"Параметры: a={a}, b={b}, c={c}, d={d}");
        Console.WriteLine();

        var target = "1111111111110000000000111111111111111111111111100000111111111110";
        
        Individual.SetDefaultGeneLength(target.Length);
        
        FitnessCalc.SetSolution(target);
        
        int populationSize = Math.Max(a, 50);
        Population myPop = new Population(populationSize, true);
        
        int generationCount = 0;
        
        Console.WriteLine("Начало эволюции...");
        Console.WriteLine($"Целевое решение: {target}");
        Console.WriteLine($"Размер популяции: {populationSize}");
        Console.WriteLine($"Длина гена: {target.Length}");
        Console.WriteLine();

        while (myPop.GetFittest().GetFitness() < FitnessCalc.GetMaxFitness())
        {
            generationCount++;
            Console.WriteLine($"Генерация: {generationCount} Фитнес-функция: {myPop.GetFittest().GetFitness()}/{FitnessCalc.GetMaxFitness()}");
            
            myPop = Algorithm.EvolvePopulation(myPop);
        }

        Console.WriteLine();
        Console.WriteLine("Решение найдено!");
        
        Console.WriteLine($"Генерация: {generationCount}");
        Console.WriteLine($"Лучшая фитнес-функция: {myPop.GetFittest().GetFitness()}/{FitnessCalc.GetMaxFitness()}");
        Console.WriteLine("Геном лучшей особи:");
        Console.WriteLine(myPop.GetFittest());
        Console.WriteLine($"{target} - Результат");
        Console.ReadLine();
    }
}
