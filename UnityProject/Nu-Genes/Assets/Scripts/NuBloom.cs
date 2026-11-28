using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json.Linq;
using Unity.VisualScripting;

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

    void Awake() {
        speciesName = "NuBloom";
        chroms = new Chromosome[totalChroms, 2];
        //FOR STRUCTURAL CONSISTENCY + TO CUT DOWN LOOKUP TIMES
        //Always set 0:Color > 1:Height > 1:Shape > 2:Place > 3:Spots
        SetChromosome(0, "Color", "B", "W");
        SetChromosome(1, "Height", "t", "t");
        SetChromosome(1, "Shape", "l", "l");
        SetChromosome(2, "Place", "A", "a");
        SetChromosome(3, "Spots", "S", "S");
        //PrintGenes();
        DeterminePhenotypes();
    }
    //This function handles getting every phenotype determined
    protected override void DeterminePhenotypes() {
        DeterminePhenotype(2, "Place");
        DeterminePhenotype(1, "Height");
        DeterminePhenotype(1, "Shape");
        DeterminePhenotype(0, "Color");
        DeterminePhenotype(3, "Spots");
    }
    //This function determines exactly one phenotype based on arguments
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
    //YET TO IMPLEMENT
    protected override Gamete ProduceGametes() {
        throw new System.NotImplementedException();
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
            if (!f.activeInHierarchy) continue;
            var t = f.transform.Find("Fill");
            if (t != null)
            {
                var s = t.gameObject.GetComponent<SpriteRenderer>();
                s.color = c;
            }
        }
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
    }
    
    void DetermineHeight(string a1, string a2, string r)
    {
        if (r.Equals("Dom") || (r.Equals("Rec") && a2.Equals("T")))
        {
            stem.GetComponent<SpriteRenderer>().sprite = stemSpr[0];
            //HEAD FLOWER
            flowers[0].transform.position = new Vector3(0.084f, 1.321f, 0);
            flowers[0].transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            //STEM TOP FLOWER
            flowers[1].transform.position = new Vector3(-0.575f, 0.384f, 0);
            flowers[1].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            //STEM MIDDLE FLOWER
            flowers[2].transform.position = new Vector3(-0.017f, -0.571f, 0);
            flowers[2].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            //STEM BOTTOM FLOWER
            flowers[2].transform.position = new Vector3(-0.017f, -0.571f, 0);
            flowers[2].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            //STEM TOP LEAF
            leaves[0].transform.position = new Vector3(-0.213f, -0.029f, 0);
            leaves[0].transform.localScale = new Vector3(1, 1, 1);
            //STEM MIDDLE LEAF
            leaves[1].transform.position = new Vector3(-0.407f, -0.987f, 0);
            leaves[1].transform.localScale = new Vector3(1, 1, 1);
            //STEM BOTTOM LEAF
            leaves[2].transform.position = new Vector3(-0.029f, -1.944f, 0);
            leaves[2].transform.localScale = new Vector3(1, 1, 1);
        } else
        {
            stem.GetComponent<SpriteRenderer>().sprite = stemSpr[1];
            //HEAD FLOWER
            flowers[0].transform.position = new Vector3(0.078f, -0.048f, 0);
            flowers[0].transform.localScale = new Vector3(0.65f, 0.65f, 0.65f);
            //STEM TOP FLOWER
            flowers[1].transform.position = new Vector3(-0.456f, -0.697f, 0);
            flowers[1].transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            //STEM MIDDLE FLOWER
            flowers[2].transform.position = new Vector3(0.021f, -1.558f, 0);
            flowers[2].transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            //STEM BOTTOM FLOWER
            flowers[3].SetActive(false);
            //STEM TOP LEAF
            leaves[0].transform.position = new Vector3(-0.162f, -1.28f, 0);
            leaves[0].transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            //STEM MIDDLE LEAF
            leaves[1].transform.position = new Vector3(-0.2f, -1.94f, 0);
            leaves[1].transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            //STEM BOTTOM LEAF
            leaves[2].SetActive(false);
        }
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
}