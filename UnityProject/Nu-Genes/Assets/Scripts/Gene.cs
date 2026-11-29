using UnityEngine;

public class Gene
{
    [SerializeField] string genotype;
    [SerializeField] string allele;
    
    public string Genotype {
        get {return genotype;}
        set {Debug.Log("Please use the SetGenotype function");}
    }

    public string Allele {
        get {return allele;}
        set {Debug.Log("Please use the SetGenotype function");}
    }

    public void SetGenotype(string gen)
    {
        genotype = gen;
    }

    public void SetAllele(string a)
    {
        allele = a;
    }
    //Creates a duplicate object of the gene
    //I don't think this function will be needed, but I'll leave it just in case
    public Gene Replicate()
    {
        var ng = new Gene();
        ng.SetGenotype(genotype);
        ng.SetAllele(allele);
        return ng;
    }
}
