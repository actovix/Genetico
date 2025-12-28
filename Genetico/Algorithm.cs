namespace Genetico;

public class Algorithm
{
    private static readonly double uniformRate = 0.5;
    private static readonly double mutationRate = 0.015;
    private static readonly int tournamentSize = 5;
    private static readonly bool elitism = true;

    public static Population EvolvePopulation(Population pop)
    {
        Population newPopulation = new Population(pop.Size(), false);
        if (elitism)
        {
            newPopulation.SaveIndividual(0, pop.GetFittest());
        }
        int elitismOffset;
        if (elitism)
        {
            elitismOffset = 1;
        }
        else
        {
            elitismOffset = 0;
        }
        for (int i = elitismOffset; i < pop.Size(); i++)
        {
            Individual indiv1 = TournamentSelection(pop);
            Individual indiv2 = TournamentSelection(pop);
            Individual newIndiv = Crossover(indiv1, indiv2);
            newPopulation.SaveIndividual(i, newIndiv);
        }
        for (int i = elitismOffset; i < newPopulation.Size(); i++)
        {
            Mutate(newPopulation.GetIndividual(i));
        }
        return newPopulation;
    }

    private static Individual Crossover(Individual indiv1, Individual indiv2)
    {
        Individual newSol = new Individual();
        Random random = new Random();
        for (int i = 0; i < indiv1.Size(); i++)
        {
            if (random.NextDouble() <= uniformRate)
            {
                newSol.SetGene(i, indiv1.GetGene(i));
            }
            else
            {
                newSol.SetGene(i, indiv2.GetGene(i));
            }
        }
        return newSol;
    }

    private static void Mutate(Individual indiv)
    {
        Random random = new Random();
        for (int i = 0; i < indiv.Size(); i++)
        {
            if (random.NextDouble() <= mutationRate)
            {
                byte currentGene = indiv.GetGene(i);
                byte newGene = (byte)(currentGene == 0 ? 1 : 0);
                indiv.SetGene(i, newGene);
            }
        }
    }

    public static void Invert(Individual indiv)
    {
        int size = indiv.Size();
        if (size < 3) return;

        int part1End = size / 3;
        int part2End = 2 * size / 3;

        for (int i = part1End; i < part2End; i++)
        {
            int j = part2End - 1 - (i - part1End);
            if (i < j)
            {
                byte temp = indiv.GetGene(i);
                indiv.SetGene(i, indiv.GetGene(j));
                indiv.SetGene(j, temp);
            }
        }
    }

    private static Individual TournamentSelection(Population pop)
    {
        Random random = new Random();
        Population tournament = new Population(tournamentSize, false);
        for (int i = 0; i < tournamentSize; i++)
        {
            int randomId = (int)(random.NextDouble() * pop.Size());
            tournament.SaveIndividual(i, pop.GetIndividual(randomId));
        }
        Individual fittest = tournament.GetFittest();
        return fittest;
    }
}

