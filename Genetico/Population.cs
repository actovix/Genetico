namespace Genetico;

public class Population
{
    private Individual[] individuals;

    public Population(int populationSize, bool initialize)
    {
        individuals = new Individual[populationSize];
        if (initialize)
        {
            for (int i = 0; i < Size(); i++)
            {
                Individual newIndividual = new Individual();
                newIndividual.GenerateIndividual();
                SaveIndividual(i, newIndividual);
            }
        }
    }

    public Individual GetIndividual(int index)
    {
        return individuals[index];
    }

    public Individual GetFittest()
    {
        Individual fittest = individuals[0];
        for (int i = 0; i < Size(); i++)
        {
            if (fittest.GetFitness() <= GetIndividual(i).GetFitness())
            {
                fittest = GetIndividual(i);
            }
        }
        return fittest;
    }

    public int Size()
    {
        return individuals.Length;
    }

    public void SaveIndividual(int index, Individual indiv)
    {
        individuals[index] = indiv;
    }
}

