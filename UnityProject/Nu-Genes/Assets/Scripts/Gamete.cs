using System.Collections.Generic;
using UnityEngine;

public class Gamete {
    List<Chromosome> chromosomes = new List<Chromosome>();

    public void AddChromosome(Chromosome nc)
    {
        chromosomes.Add(nc);
    }
    // A get function for the chromosomes list
    // The id input is used as the id of the chromosome. It is expected that the chromosomes are
    // passed to the Gamete in order of their id, and that the id should correspond to its index
    // in the list. However, if the two do not match, it linearly searches the list instead
    public Chromosome GetChromosome(int id)
    {
        if (chromosomes[id].ChromID == id)
        {
            return chromosomes[id];
        } else
        {
            foreach (Chromosome c in chromosomes)
            {
                if (c.ChromID == id)
                {
                    return c;
                }
            }
        }
        return new Chromosome();
    }
}