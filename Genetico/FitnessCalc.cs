namespace Genetico;

public class FitnessCalc
{
    private static byte[] solution = new byte[64];

    public static void SetSolution(byte[] newSolution)
    {
        solution = newSolution;
    }

    public static void SetSolution(string newSolution)
    {
        solution = new byte[newSolution.Length];
        for (int i = 0; i < newSolution.Length; i++)
        {
            string character = newSolution.Substring(i, 1);
            if (character.Contains("0") || character.Contains("1"))
            {
                solution[i] = byte.Parse(character);
            }
            else
            {
                solution[i] = 0;
            }
        }
    }

    public static int GetFitness(Individual individual)
    {
        int fitness = 0;
        for (int i = 0; i < individual.Size() && i < solution.Length; i++)
        {
            if (individual.GetGene(i) == solution[i])
            {
                fitness++;
            }
        }
        return fitness;
    }

    public static int GetMaxFitness()
    {
        int maxFitness = solution.Length;
        return maxFitness;
    }
}

