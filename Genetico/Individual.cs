namespace Genetico;

public class Individual
{
    private static int defaultGeneLength = 64;
    private byte[] genes = new byte[defaultGeneLength];
    private int fitness = 0;

    public void GenerateIndividual()
    {
        Random random = new Random();
        for (int i = 0; i < Size(); i++)
        {
            byte gene = (byte)Math.Round(random.NextDouble());
            genes[i] = gene;
        }
    }

    public static void SetDefaultGeneLength(int length)
    {
        defaultGeneLength = length;
    }

    public byte GetGene(int index)
    {
        return genes[index];
    }

    public void SetGene(int index, byte value)
    {
        genes[index] = value;
        fitness = 0;
    }

    public int Size()
    {
        return genes.Length;
    }

    public int GetFitness()
    {
        if (fitness == 0)
        {
            fitness = FitnessCalc.GetFitness(this);
        }
        return fitness;
    }

    public override string ToString()
    {
        string geneString = "";
        for (int i = 0; i < Size(); i++)
        {
            geneString += GetGene(i);
        }
        return geneString;
    }
}

