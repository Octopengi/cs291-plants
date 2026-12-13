using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FlowerSelect : MonoBehaviour {
    GameObject selected = null;
    NuBloom nbScript = null;
    Crossbreed crossbreed;

    [SerializeField] TMP_Dropdown geneDropdown;
    [SerializeField] TMP_Dropdown allele1Dropdown;
    [SerializeField] TMP_Dropdown allele2Dropdown;
    [SerializeField] Button enter;
    [SerializeField] GameObject genePanel;
    [SerializeField] GameObject camObj;
    [SerializeField] GameObject[] camSpots;

    int currCamSpot = 0;

    void Start() {
        crossbreed = Crossbreed.instance;
        List<string> egg = new List<string>(){};
        genePanel.SetActive(false);
        camObj.transform.position = camSpots[0].transform.position;
    }

    void Update() {
        if (crossbreed == null) crossbreed = Crossbreed.instance;
        var mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        if (Input.GetMouseButtonDown(0))
        {
            var col = Physics2D.OverlapCircle(mousePos, 0.2f);
            if (col != null)
            {
                if (col.gameObject.CompareTag("NuBloom"))
                {
                    if (selected != null)
                    {
                        nbScript.ToggleLabelBacking(false);
                    }
                    selected = col.gameObject;
                    nbScript = selected.GetComponent<NuBloom>();
                    genePanel.SetActive(true); nbScript.ToggleLabelBacking(true);
                }
            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (selected != null) {
                nbScript.ToggleLabelBacking(false);
                selected = null; nbScript = null;
                genePanel.SetActive(false); 
            }
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow)) {
            if (currCamSpot > 0) {
                currCamSpot--; camObj.transform.position = camSpots[currCamSpot].transform.position;
            }
        }
        if (Input.GetKeyDown(KeyCode.RightArrow)) {
            if (currCamSpot < camSpots.Length - 1) {
                currCamSpot++; camObj.transform.position = camSpots[currCamSpot].transform.position;
            }
        }
    }

    public void OnGeneSelect()
    {
        string gene = geneDropdown.options[geneDropdown.value].text;
        allele1Dropdown.ClearOptions(); allele2Dropdown.ClearOptions(); List<string> alleles;
        switch(gene)
        {
            case "Color": alleles = new List<string>() {"W", "R", "B"}; break;
            case "Height": alleles = new List<string>() {"T", "t"}; break;
            case "Shape": alleles = new List<string>() {"L", "l"}; break;
            case "Place": alleles = new List<string>() {"A", "a"}; break;
            case "Spots": alleles = new List<string>() {"S", "R", "Y"}; break;
            default: alleles = new List<string>() {"G", "G"}; break;
        }
        allele1Dropdown.AddOptions(alleles); allele2Dropdown.AddOptions(alleles);
        allele1Dropdown.value = 0; allele2Dropdown.value = 0;
        allele1Dropdown.RefreshShownValue(); allele2Dropdown.RefreshShownValue();
    }

    public void ChangeGene()
    {
        if (nbScript == null)
        {
            if (selected != null)
            {
                nbScript = selected.GetComponent<NuBloom>();
                nbScript.ToggleLabelBacking(true);
            } else
            {
                Debug.Log("How did you pull that one off?");
            }
        }

        string gene = geneDropdown.options[geneDropdown.value].text;
        string a1 = allele1Dropdown.options[allele1Dropdown.value].text;
        string a2 = allele2Dropdown.options[allele2Dropdown.value].text;
        nbScript.SetChromosome(gene, a1, a2);
    }
}