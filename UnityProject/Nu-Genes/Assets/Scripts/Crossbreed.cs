using UnityEngine;

public class Crossbreed : MonoBehaviour
{
    public static Crossbreed instance;

    [SerializeField] GameObject baseNubloom;
    [SerializeField] GameObject parent1;
    [SerializeField] GameObject parent2;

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
    }
}