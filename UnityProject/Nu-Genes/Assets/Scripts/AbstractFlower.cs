using System.Collections.Generic;
using UnityEngine;

public abstract class AbstractFlower : MonoBehaviour
{
    protected Chromosome[,] chroms;
    protected string speciesName; // This variable should be set in a child class of AbstractFlower
    public string SpeciesName { get {return speciesName;} } //Nothing is allowed to change the species name
    protected int totalChroms;

    public int TotalChroms
    {
        get {return totalChroms;}
        set {Debug.Log("This value cannot be modified");}
    }

    protected abstract void DeterminePhenotypes();
    protected abstract void DeterminePhenotype(int id, string g);
    public abstract Gamete[] ProduceGametes();
    public abstract void SetChromosomesFromGametes(Gamete g1, Gamete g2);
}
