using UnityEngine;

public class Crossbreed : MonoBehaviour
{
    public static Crossbreed instance;

    [SerializeField] GameObject baseNubloom;
    [SerializeField] GameObject parent1;
    [SerializeField] GameObject parent2;
    [SerializeField] GameObject testDummy;

    [Header("Testing In Sets")]
    [SerializeField] GameObject[] parentSet1;
    [SerializeField] GameObject[] parentSet2;
    [SerializeField] GameObject[] parentSet3;
    [SerializeField] GameObject[] parentSet4;
    [SerializeField] GameObject[] parentSet5;

    [SerializeField] bool replaceParentsAfterBreeding = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this; DontDestroyOnLoad(this.gameObject);
        } else
        {
            Destroy(this.gameObject); return;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CrossbreedNB();
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            CrossbreedNB(parentSet1, parentSet2);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            CrossbreedNB(parentSet2, parentSet3);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            CrossbreedNB(parentSet3, parentSet4);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            CrossbreedNB(parentSet4, parentSet5);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            CrossbreedNB(parentSet1, parentSet2);
            CrossbreedNB(parentSet2, parentSet3);
            CrossbreedNB(parentSet3, parentSet4);
            CrossbreedNB(parentSet4, parentSet5);
        }
    }

    public void AddParent(GameObject p)
    {
        if (parent1 == null) { parent1 = p; return;}
        else if (parent2 == null) { parent2 = p; return;}
        else {Debug.Log("Already have two parents");}
    }

    public void ClearParents()
    {
        parent1 = null; parent2 = null;
    }

    void CrossbreedNB()
    {
        if (parent1 == null || parent2 == null)
        {
            Debug.Log("Two parents are needed to crossbreed");
            return;
        }
        var nb1 = parent1.GetComponent<AbstractFlower>();
        var nb2 = parent2.GetComponent<AbstractFlower>();
        if (!nb1.SpeciesName.Equals(nb2.SpeciesName))
        {
            Debug.Log("The two parent flowers are not the same species. Parents need to be provided again.");
            ClearParents();
        }
        // pause champ i forgot that the flower class has the function for producing gametes
        Gamete[] p1g = nb1.ProduceGametes();
        Gamete[] p2g = nb2.ProduceGametes();

        Gamete g1 = p1g[Random.Range(0, p1g.Length)];
        Gamete g2 = p2g[Random.Range(0, p2g.Length)];
        
        if (replaceParentsAfterBreeding) {
            nb1.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
            nb2.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
        } else if (testDummy != null) {
            var nbo = testDummy.GetComponent<AbstractFlower>();
            nbo.SetChromosomesFromGametes(g1, g2);
        } else {
            var nb = Instantiate(baseNubloom); nb.transform.position = Vector3.zero;
            var nbo = nb.GetComponent<AbstractFlower>(); nbo.SetChromosomesFromGametes(g1, g2);
        }
    }
    //Overload for testing in sets
    void CrossbreedNB(GameObject[] parents, GameObject[] offspring)
    {
        if (parents[0] == null || parents[1] == null)
        {
            Debug.Log("Two parents are needed to crossbreed");
            return;
        }
        var nb1 = parents[0].GetComponent<AbstractFlower>();
        var nb2 = parents[1].GetComponent<AbstractFlower>();
        if (!nb1.SpeciesName.Equals(nb2.SpeciesName))
        {
            Debug.Log("The two parent flowers are not the same species. Parents need to be provided again.");
            ClearParents();
        }
        // pause champ i forgot that the flower class has the function for producing gametes
        Gamete[] p1g = nb1.ProduceGametes();
        Gamete[] p2g = nb2.ProduceGametes();

        Gamete g1 = p1g[Random.Range(0, p1g.Length)];
        Gamete g2 = p2g[Random.Range(0, p2g.Length)];
        
        if (replaceParentsAfterBreeding) {
            nb1.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
            nb2.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
        } else {
            foreach (GameObject g in offspring)
            {
                var nbo = g.GetComponent<AbstractFlower>();
                nbo.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
            }
        }
    }
}