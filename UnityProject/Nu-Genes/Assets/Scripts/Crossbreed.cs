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

    [Header("Testing Two Parents with More Offspring")]
    [SerializeField] GameObject[] parentSet1A;
    [SerializeField] GameObject[] offspringSet1A;

    [SerializeField] bool replaceParentsAfterBreeding = false;

    void Awake() {
        if (instance == null)
        {
            instance = this; DontDestroyOnLoad(this.gameObject);
        } else
        {
            Destroy(this.gameObject); return;
        }
    }

    void Update() {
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
        if (Input.GetKeyDown(KeyCode.Alpha0)) {
            CrossbreedNB(parentSet1A, offspringSet1A);
        }
    }

    public void AddParent(GameObject p) {
        if (parent1 == null) { parent1 = p; return;}
        else if (parent2 == null) { parent2 = p; return;}
        else {Debug.Log("Already have two parents");}
    }

    public void ClearParents() {
        parent1 = null; parent2 = null;
    }

    //The crossbreeding function for the NuBloom flower | Uses two provided game objects > One offspring
    void CrossbreedNB() {
        //Some validation checks first
        if (parent1 == null || parent2 == null) { //If two parents aren't provided, return
            Debug.Log("Two parents are needed to crossbreed");
            return;
        }
        var nb1 = parent1.GetComponent<AbstractFlower>();
        var nb2 = parent2.GetComponent<AbstractFlower>();
        if (!nb1.SpeciesName.Equals(nb2.SpeciesName)) { //If the two selected parents aren't the same species, returns and removes selections
            Debug.Log("The two parent flowers are not the same species. Parents need to be provided again.");
            ClearParents(); return;
        }
        //Arrays of gamete objects created by the parent flower objects
        Gamete[] p1g = nb1.ProduceGametes(); Gamete[] p2g = nb2.ProduceGametes();
        //Following along the breeding process, one of the produced gametes from each parent
        // is chosen to pass down to the offspring
        Gamete g1 = p1g[Random.Range(0, p1g.Length)]; Gamete g2 = p2g[Random.Range(0, p2g.Length)];
        
        //If a pre-instantiated object has been provided to act as the offspring,
        //Then the selected gametes are passed to that object to set chromosomes
        if (testDummy != null) {
            var nbo = testDummy.GetComponent<AbstractFlower>();
            nbo.SetChromosomesFromGametes(g1, g2);
        } else { //Otherwise, a new GameObject is instantiated, and gametes are passed to that
            var nb = Instantiate(baseNubloom); nb.transform.position = Vector3.zero;
            var nbo = nb.GetComponent<AbstractFlower>(); nbo.SetChromosomesFromGametes(g1, g2);
        }
    }
    
    //Uses an array of parent objects, and an array of offspring objects
    void CrossbreedNB(GameObject[] parents, GameObject[] offspring) {
        //Validation checks, yay!
        if (parents[0] == null || parents[1] == null) {//If the first two indexes are empty, it is treated as having no parents
            Debug.Log("Two parents are needed to crossbreed");
            return;
        }
        var nb1 = parents[0].GetComponent<AbstractFlower>();
        var nb2 = parents[1].GetComponent<AbstractFlower>();
        if (!nb1.SpeciesName.Equals(nb2.SpeciesName)) { //If the two parents are not the same species, returns
            Debug.Log("The two parent flowers are not the same species. Parents need to be provided again.");
            return;
        }
        //Arrays of gamete objects created by the parent flower objects
        Gamete[] p1g = nb1.ProduceGametes(); Gamete[] p2g = nb2.ProduceGametes();
        //For each offspring flower object provided, one gamete from each pool is selected at random
        // and passed to that offspring object to have its chromosomes set
        foreach (GameObject g in offspring)
        {
            var nbo = g.GetComponent<AbstractFlower>();
            nbo.SetChromosomesFromGametes(p1g[Random.Range(0, p1g.Length)], p2g[Random.Range(0, p2g.Length)]);
        }
    }
}