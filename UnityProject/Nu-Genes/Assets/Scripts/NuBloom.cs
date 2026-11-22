using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;

public class NuBloom : AbstractFlower
{
    [Header("Phenotypes")]
    string leafShape; string height;
    string placement; string color;
    string spots;

    [Header("Objects")]
    [SerializeField] GameObject[] flowers;
    [SerializeField] GameObject[] leaves;
    [SerializeField] GameObject stem;
    
    [Header("Sprites")]
    [SerializeField] Sprite[] leafSpr;
    [SerializeField] Sprite[] stemSpr;

    [Header("Colors")]
    [SerializeField] Color nbRed;
    [SerializeField] Color nbWhite;
    [SerializeField] Color nbBlue;

    int totalChroms = 4;

    //Honestly don't know why I attempted a dictionary version because it wouldn't structurally be different
    //This also reminds me that I have a lot of code clean up to do after the
    //phenotype functions are all finished
    Dictionary<int, Chromosome[]> chromsD = new Dictionary<int, Chromosome[]>();

    void Awake() {
        speciesName = "NuBloom";
        chroms = new Chromosome[totalChroms, 2];
        //FOR STRUCTURAL CONSISTENCY + TO CUT DOWN LOOKUP TIMES
        //Always set 0:Color > 1:Height > 1:Shape > 2:Place > 3:Spots
        SetChromosome(0, "Color", "B", "W");
        SetChromosome(1, "Height", "T", "T");
        SetChromosome(1, "Shape", "l", "l");
        SetChromosome(2, "Place", "A", "a");
        SetChromosome(3, "Spots", "Y", "S");
        //PrintGenes();
        DeterminePhenotypes();
    }

    protected override void DeterminePhenotypes() {
        //DetermineColor();
        DeterminePhenotype(2, "Place");
        DeterminePhenotype(1, "Height");
        DeterminePhenotype(1, "Shape");
        DeterminePhenotype(0, "Color");
        DeterminePhenotype(3, "Spots");
    }

    protected override void DeterminePhenotype(int id, string g)
    {
        string a1 = chroms[id, 0].GetGene(g).Allele;
        string a2 = chroms[id, 1].GetGene(g).Allele;

        var json = Resources.Load<TextAsset>(speciesName + "_" + g);
        var data = JObject.Parse(json.text);
        var a1id = (int)data[g][a1]; var a2id = (int)data[g][a2];

        string r = data["Relation"][a1id][a2id].ToString();

        switch(g)
        {
            case "Place": DeterminePlace(a1, a2, r); break;
            case "Color": DetermineColor(a1, a2, r); break;
            case "Spots": DetermineSpots(a1, a2, r); break;
            case "Shape": DetermineShape(a1, a2, r); break;
            case "Height": DetermineHeight(a1, a2, r); break;
        }
    }

    protected override Gamete ProduceGametes() {
        throw new System.NotImplementedException();
    }
    //NuBloom's function for determining what color should be used for the phenotype
    void DetermineColor() {
        Color c = new Color(0,0,0,0);
        //Color should always be on Chromosome 0 for NuBloom
        string a1 = chroms[0, 0].GetGene("Color").Allele; //References chromosome 0, to reference gene 0 of the chromosome, to get one of the alleles held by the chromosome
        string a2 = chroms[0, 1].GetGene("Color").Allele; //References chromosome 0, to reference gene 1 of the chromosome, to get the other alleles held by the chromosome

        var json = Resources.Load<TextAsset>(speciesName + "_Color");
        var data = JObject.Parse(json.text);
        var a1id = (int)data["Color"][a1]; var a2id = (int)data["Color"][a2];

        string r = data["Relation"][a1id][a2id].ToString();

        if (r.Equals("IncDom")) {
            c = new Color();
            switch (a1) {
                case "R": c += nbRed; break;
                case "W": c += nbWhite; break;
                case "B": c += nbBlue; break;
            }
            switch (a2) {
                case "R": c += nbRed; break;
                case "W": c += nbWhite; break;
                case "B": c += nbBlue; break;
            }
            c /= 2.0f;
        }

        foreach (GameObject f in flowers) {
            var t = f.transform.Find("Fill");
            if (t != null)
            {
                var s = t.gameObject.GetComponent<SpriteRenderer>();
                s.color = c;
            }
        }
    }

    void DetermineColor(string a1, string a2, string r) {
        Color c = new Color(0,0,0,0);

        if (r.Equals("IncDom")) {
            c = new Color();
            switch (a1) {
                case "R": c += nbRed; break;
                case "W": c += nbWhite; break;
                case "B": c += nbBlue; break;
            }
            switch (a2) {
                case "R": c += nbRed; break;
                case "W": c += nbWhite; break;
                case "B": c += nbBlue; break;
            }
            c /= 2.0f;
        }

        foreach (GameObject f in flowers) {
            if (!f.activeInHierarchy) return;
            var t = f.transform.Find("Fill");
            if (t != null)
            {
                var s = t.gameObject.GetComponent<SpriteRenderer>();
                s.color = c;
            }
        }
    }

    void DetermineSpots()
    {
        //Spots should always be on chromosome 3 for NuBloom
        string a1 = chroms[3, 0].GetGene("Spots").Allele;
        string a2 = chroms[3, 1].GetGene("Spots").Allele;

        var json = Resources.Load<TextAsset>(speciesName + "_Spots");
        var data = JObject.Parse(json.text);
        var a1id = (int)data["Spots"][a1]; var a2id = (int)data["Spots"][a2];

        string r = data["Relation"][a1id][a2id].ToString();

        if (r.Equals("Codom"))
        {
            if (a1.Equals("Y") || a2.Equals("Y"))
            {
                foreach (GameObject f in flowers)
                {
                    var ySpots = f.transform.Find("YellowSpots"); ySpots.gameObject.SetActive(true);
                }
            }
            if (a1.Equals("R") || a2.Equals("R"))
            {
                foreach (GameObject f in flowers)
                {
                    var rSpots = f.transform.Find("RedSpots"); rSpots.gameObject.SetActive(true);
                }
            }
        } 
    }

    void DetermineSpots(string a1, string a2, string r)
    {
        if (r.Equals("Codom"))
        {
            foreach (GameObject f in flowers)
            {
                if (!f.activeInHierarchy) return;
                var ySpots = f.transform.Find("YellowSpots"); ySpots.gameObject.SetActive(false);
                var rSpots = f.transform.Find("RedSpots"); rSpots.gameObject.SetActive(false);

                if (a1.Equals("Y") || a2.Equals("Y")) ySpots.gameObject.SetActive(true);
                if (a1.Equals("R") || a2.Equals("R")) rSpots.gameObject.SetActive(true);
            }
        }
    }
    //YET TO IMPLEMENT
    //Instead of having one object that's set up for the short stem and one that's set up for the long stem,
    //Only the one object will be needed (The long stem one since that's what's currently wired up)
    //This function will select the corresponding stem sprite, and then change the position / scale / rotation
    //Of the objects for the flowers and leaves
    void DetermineHeight(string a1, string a2, string r)
    {
        
    }

    void DetermineShape(string a1, string a2, string r)
    {
        if (r.Equals("Dom") || (r.Equals("Rec") && a2.Equals("L")))
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                leaves[i].gameObject.GetComponent<SpriteRenderer>().sprite = leafSpr[0];
            }
        } else
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                leaves[i].gameObject.GetComponent<SpriteRenderer>().sprite = leafSpr[1];
            }
        }
    }
    //After the height function is finished, this Place function needs to be adjusted so that it doesn't touch
    //The flower objects that have been turned off due to height adjustment.
    //Alternatively, we can have Place called first so the flowers set as active / inactive by the height
    //function are final
    void DeterminePlace(string a1, string a2, string r)
    {
        if (r.Equals("Dom") || (r.Equals("Rec") && a2.Equals("A")))
        {
            for (int i = 1; i < flowers.Length; i++)
            {
                flowers[i].gameObject.SetActive(true);
            }
        } else
        {
            for (int i = 1; i < flowers.Length; i++)
            {
                flowers[i].gameObject.SetActive(false);
            }
        }
    }

    void SetChromosome(int id, string gen, string a1, string a2)
    {
        if (id > totalChroms-1) { Debug.Log("TRIED SETTING CHROMOSOME ID OUT OF RANGE"); return; }
        if (chroms[id, 0] == null || chroms[id, 1] == null)
        {
            for (int i = 0; i < 2; i++)
            {
                var newChrom = new Chromosome();
                newChrom.SetID(id);
                chroms[id, i] = newChrom;
            }
        }
        chroms[id, 0].SetGene(gen, a1);
        chroms[id, 1].SetGene(gen, a2);
    }
    
    public void PrintGenes()
    {
        string line = "+++++\n";
        for (int i = 0; i < totalChroms; i++)
        {
            line += "CHROMOSOME: " + i + "\n";
            List<Gene> c1gs = chroms[i, 0].GetGenes();
            List<Gene> c2gs = chroms[i, 1].GetGenes();
            for (int j = 0; j < c1gs.Count; j++)
            {
                line += c1gs[j].Genotype + " | ";
                line += c1gs[j].Allele;
                line += c2gs[j].Allele;
                line += "\n";
            }
            line += "\n";
        }
        Debug.Log(line);
    }
    //Setting chromosomes using the dictionary approach
    void SetChromosomeD(int id, string gen, string a1, string a2)
    {
        if (id > totalChroms-1) { Debug.Log("TRIED SETTING CHROMOSOME ID OUT OF RANGE"); return; }
        if (!chromsD.ContainsKey(id))
        {
            chromsD.Add(id, new Chromosome[2]);
        }
        if (chromsD[id][0] == null || chromsD[id][1] == null)
        {
            for (int i = 0; i < 2; i++)
            {
                var c = new Chromosome();
                c.SetID(id);
                chromsD[id][i] = c;
            }
        }
        chromsD[id][0].SetGene(gen, a1);
        chromsD[id][1].SetGene(gen, a2);
    }
}