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
}
