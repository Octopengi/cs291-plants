using System.Collections.Generic;
using UnityEngine;

public class Chromosome
{
    [SerializeField] int chromID; // The number of the chromosome for working with homologous pairs
    [SerializeField] float recombFreq = 0.5f; // This needs to be as a decimal value
    List<Gene> genes = new List<Gene>(); // What genes does this specific chromosome have?

    public int ChromID {
        get {return chromID;}
        set {Debug.Log("Please use the dedicated SetID funtion"); }
    }

    public float RecombFreq
    {
        get {return recombFreq;}
        set {Debug.Log("No");}
    }
    
    public void SetID(int id) {
        chromID = id;
    }

    public void SetGene(string gen, string a) {
        //Checks to see if there is already a gene for the specified genotype
        foreach (Gene g in genes)
        {
            //If it finds that gene, it sets the allele of the gene, and then returns
            if (g.Genotype.Equals(gen))
            {
                g.SetAllele(a); return;
            }
        }
        //If the gene is not found, then a new gene is created
        var newGen = new Gene();
        newGen.SetGenotype(gen); newGen.SetAllele(a);
        genes.Add(newGen);
    }
    //Get a specific gene in the chromosome by the genotype of the gene.
    public Gene GetGene(string gen) {
        foreach (Gene g in genes)
        {
            if (g.Genotype.Equals(gen)) return g;
        }
        return new Gene();
    }
    //Get a specific gene in the chromosome by the index of the gene in the list.
    public Gene GetGene(int i) {
        return genes[i];
    }
    //Get the full list of the chromosomes genes
    public List<Gene> GetGenes() {
        return genes;
    }

    public Chromosome Replicate() {
        var nc = new Chromosome();
        nc.SetID(this.chromID);
        foreach (Gene g in genes)
        {
            nc.SetGene(g.Genotype, g.Allele);
        }
        return nc;
    }

    public void Recombine(Chromosome other)
    {
        List<Gene> otherGenes = other.GetGenes();
        for (int i = 0; i < genes.Count; i++)
        {
            if (Random.value <= recombFreq)
            {
                other.SetGene(genes[i].Genotype, genes[i].Allele);
                SetGene(otherGenes[i].Genotype, otherGenes[i].Allele);
            }
        }
    }
}
