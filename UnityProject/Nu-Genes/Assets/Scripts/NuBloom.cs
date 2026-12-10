using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Converters;
using Unity.VisualScripting;
using TMPro;

public class NuBloom : AbstractFlower
{
    [Header("Debug Values")]
    [SerializeField] bool useProvidedAlleles = false;

    //For if an instance is created and the value of useProvidedAlleles needs to be changed
    public void UseProvidedAlleles(bool u)
    {
        useProvidedAlleles = u;
    }

    [Header("Alleles - For Debugging")]
    [SerializeField] string shape;
    [SerializeField] string height;
    [SerializeField] string place;
    [SerializeField] string color;
    [SerializeField] string spots;

    [Header("Objects")]
    [SerializeField] GameObject[] flowers;
    [SerializeField] GameObject[] leaves;
    [SerializeField] GameObject stem;
    [SerializeField] Transform label;
    [SerializeField] GameObject labelBacking;
    
    [Header("Sprites")]
    [SerializeField] Sprite[] leafSpr;
    [SerializeField] Sprite[] stemSpr;

    [Header("Colors")]
    [SerializeField] Color nbRed;
    [SerializeField] Color nbWhite;
    [SerializeField] Color nbBlue;

    void Awake() {
        totalChroms = 4;
        speciesName = "NuBloom";
        chroms = new Chromosome[totalChroms, 2];
        labelBacking.SetActive(false);
        //FOR STRUCTURAL CONSISTENCY + TO CUT DOWN LOOKUP TIMES
        //Always set 0:Color > 1:Height > 1:Shape > 2:Place > 3:Spots
        if (useProvidedAlleles)
        {
            SetChromosome(0, "Color", color[0].ToString(), color[1].ToString());
            SetChromosome(1, "Height", height[0].ToString(), height[1].ToString());
            SetChromosome(1, "Shape", shape[0].ToString(), shape[1].ToString());
            SetChromosome(2, "Place", place[0].ToString(), place[1].ToString());
            SetChromosome(3, "Spots", spots[0].ToString(), spots[1].ToString());
            //PrintGenes();
            DeterminePhenotypes();
        }
    }
    //A constructor that should only be used if an instantiated flower object should use its default alleles
    //Likely won't be needed, but will be kept here because y'nevah know
    public NuBloom(bool upa)
    {
        useProvidedAlleles = upa;
        totalChroms = 4;
        speciesName = "NuBloom";
        chroms = new Chromosome[totalChroms, 2];
        //FOR STRUCTURAL CONSISTENCY + TO CUT DOWN LOOKUP TIMES
        //Always set 0:Color > 1:Height > 1:Shape > 2:Place > 3:Spots
        if (useProvidedAlleles)
        {
            SetChromosome(0, "Color", color[0].ToString(), color[1].ToString());
            SetChromosome(1, "Height", height[0].ToString(), height[1].ToString());
            SetChromosome(1, "Shape", shape[0].ToString(), shape[1].ToString());
            SetChromosome(2, "Place", place[0].ToString(), place[1].ToString());
            SetChromosome(3, "Spots", spots[0].ToString(), spots[1].ToString());
            //PrintGenes();
            DeterminePhenotypes();
        }
    }

    //This function handles getting every phenotype determined
    protected override void DeterminePhenotypes() {
        DeterminePhenotype(2, "Place");
        DeterminePhenotype(1, "Height");
        DeterminePhenotype(1, "Shape");
        DeterminePhenotype(0, "Color");
        DeterminePhenotype(3, "Spots");
        UpdateLabel();
    }
    
    //This function determines exactly one phenotype based on arguments
    protected override void DeterminePhenotype(int id, string g)
    {
        //Puts the two alleles into temporary variables for easier access
        string a1 = chroms[id, 0].GetGene(g).Allele;
        string a2 = chroms[id, 1].GetGene(g).Allele;
        //Loads the JSON file of allele relations, for appropriate gene
        var json = Resources.Load<TextAsset>(speciesName + "_" + g);
        var data = JObject.Parse(json.text);
        var a1id = (int)data[g][a1]; var a2id = (int)data[g][a2];
        //After the JSON is loaded and parsed, the label of the relation is put into a variable
        string r = data["Relation"][a1id][a2id].ToString();
        //Depending on the gene (g) being checked, calls that corresponding function,
        // passing the alleles and relation as arguments
        switch(g)
        {
            case "Place": DeterminePlace(a1, a2, r); break;
            case "Color": DetermineColor(a1, a2, r); break;
            case "Spots": DetermineSpots(a1, a2, r); break;
            case "Shape": DetermineShape(a1, a2, r); break;
            case "Height": DetermineHeight(a1, a2, r); break;
        }
    }

    //Returns an array of gametes
    public override Gamete[] ProduceGametes() {
        // Creates an array of new Gametes
        Gamete[] gametes = new Gamete[4]{new Gamete(), new Gamete(), new Gamete(), new Gamete()};
        //For each chromosome pair that this flower has
        for (int i = 0; i < totalChroms; i++)
        {
            //Create replicates of the chromosomes in that pair, to be passed to the gametes
            Chromosome[] replicates = new Chromosome[4]{
                chroms[i, 0].Replicate(), chroms[i, 0].Replicate(),
                chroms[i, 1].Replicate(), chroms[i, 1].Replicate()
            };
            //Simulate recombination on the chrommosomes at indexes 1 and 2
            replicates[1].Recombine(replicates[2]);
            //Shuffles the array of replicate Chromosomes, to allow each gamete to get exactly one random chromosome
            for (int x = 0; x < replicates.Length; x++) {
                int ind = Random.Range(0, replicates.Length);
                Chromosome temp = replicates[ind];
                replicates[ind] = replicates[x]; replicates[x] = temp;
            }
            //Passes the chromosomes to the gametes
            for (int x = 0; x < gametes.Length; x++) {
                gametes[x].AddChromosome(replicates[x]);
            }
        }
        //Returns the four gametes produced.
        return gametes;
    }
    //Passes two gametes to the flower to set chromosomes from those gametes
    //This function should only be called in crossbreeding
    public override void SetChromosomesFromGametes(Gamete g1, Gamete g2)
    {
        for (int i = 0; i < totalChroms; i++)
        {
            SetChromosome(g1.GetChromosome(i), g2.GetChromosome(i));
        }

        DeterminePhenotypes();
    }

    //The next five functions here are for determining phenotypes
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
            if (!f.activeInHierarchy) continue;
            var t = f.transform.Find("Fill");
            if (t != null)
            {
                var s = t.gameObject.GetComponent<SpriteRenderer>();
                s.color = c;
            }
        }

        color = a1 + a2;
    }

    void DetermineSpots(string a1, string a2, string r)
    {
        if (r.Equals("Codom"))
        {
            foreach (GameObject f in flowers)
            {
                if (!f.activeInHierarchy) continue;
                var ySpots = f.transform.Find("YellowSpots"); ySpots.gameObject.SetActive(false);
                var rSpots = f.transform.Find("RedSpots"); rSpots.gameObject.SetActive(false);

                if (a1.Equals("Y") || a2.Equals("Y")) ySpots.gameObject.SetActive(true);
                if (a1.Equals("R") || a2.Equals("R")) rSpots.gameObject.SetActive(true);
            }
        }

        spots = a1+a2;
    }
    
    void DetermineHeight(string a1, string a2, string r)
    {
        if (r.Equals("Dom") || (r.Equals("Rec") && a2.Equals("T")))
        {
            stem.GetComponent<SpriteRenderer>().sprite = stemSpr[0];
            //HEAD FLOWER
            flowers[0].transform.localPosition = new Vector3(0, 1.644f,0);
            flowers[0].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            //STEM TOP FLOWER
            flowers[1].transform.localPosition = new Vector3(-0.32f, 0.63f, 0);
            flowers[1].transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            //STEM MIDDLE FLOWER
            flowers[2].transform.localPosition = new Vector3(0.36f, -0.23f, 0);
            flowers[2].transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            //STEM BOTTOM FLOWER
            flowers[3].transform.localPosition = new Vector3(-0.36f, -1.12f, 0);
            flowers[3].transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            //STEM TOP LEAF
            leaves[0].transform.localPosition = new Vector3(0.04f, 0.42f, 0);
            leaves[0].transform.localScale = new Vector3(1, 1, 1);
            //STEM MIDDLE LEAF
            leaves[1].transform.localPosition = new Vector3(0, -0.43f, 0);
            leaves[1].transform.localScale = new Vector3(1, 1, 1);
            //STEM BOTTOM LEAF
            leaves[2].transform.localPosition = new Vector3(-0.04f, -1.38f, 0);
            leaves[2].transform.localScale = new Vector3(1, 1, 1);
        } else
        {
            stem.GetComponent<SpriteRenderer>().sprite = stemSpr[1];
            //HEAD FLOWER
            flowers[0].transform.localPosition = new Vector3(0, 0.33f, 0);
            flowers[0].transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
            //STEM TOP FLOWER
            flowers[1].transform.localPosition = new Vector3(-0.23f, -0.53f, 0);
            flowers[1].transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            //STEM MIDDLE FLOWER
            flowers[2].transform.localPosition = new Vector3(0.27f, -1.24f, 0);
            flowers[2].transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            //STEM BOTTOM FLOWER
            flowers[3].SetActive(false);
            //STEM TOP LEAF
            leaves[0].transform.localPosition = new Vector3(0.04f, -0.77f, 0);
            leaves[0].transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            //STEM MIDDLE LEAF
            leaves[1].transform.localPosition = new Vector3(-0.02f, -1.44f, 0);
            leaves[1].transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            //STEM BOTTOM LEAF
            leaves[2].SetActive(false);
        }
        height = a1+a2;
    }

    void DetermineShape(string a1, string a2, string r)
    {
        if (r.Equals("Dom") || (r.Equals("Rec") && a2.Equals("L")))
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                if (!leaves[i].activeInHierarchy) continue;
                leaves[i].gameObject.GetComponent<SpriteRenderer>().sprite = leafSpr[0];
            }
        } else
        {
            for (int i = 0; i < leaves.Length; i++)
            {
                if (!leaves[i].activeInHierarchy) continue;
                leaves[i].gameObject.GetComponent<SpriteRenderer>().sprite = leafSpr[1];
            }
        }
        shape = a1+a2;
    }
    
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
        place = a1+a2;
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
    
    public void SetChromosome(Chromosome nc1, Chromosome nc2)
    {
        if (nc1.ChromID > totalChroms-1 || nc2.ChromID > totalChroms-1)
        {
            Debug.Log("Tried setting chromosome id out of range"); return;
        }
        if (nc1.ChromID != nc2.ChromID)
        {
            Debug.Log("Chromosome ID Mismatch"); return;
        }
        int id = nc1.ChromID;
        chroms[id, 0] = nc1; chroms[id, 1] = nc2;
    }

    public void SetChromosome(string gen, string a1, string a2)
    {
        int id;
        switch (gen)
        {
            case "Color": id = 0; break;
            case "Height": id = 1; break;
            case "Shape": id = 1; break;
            case "Place": id = 2; break;
            case "Spots": id = 3; break;
            default: Debug.Log("What did you do...."); id = 69; break;
        }
        SetChromosome(id, gen, a1, a2);
        DeterminePhenotypes();
    }

    public void ToggleLabelBacking(bool tog)
    {
        labelBacking.SetActive(tog);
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

    void UpdateLabel() {
        var txt = label.GetComponent<TMP_Text>();
        txt.text = "";
        txt.text += "0|COL:" + color + "\n";
        txt.text += "1|H:" + height + "\n";
        txt.text += "1|SHP:" + shape + "\n";
        txt.text += "2|PLC:" + place + "\n";
        txt.text += "3|SPT:" + spots;
    }
}