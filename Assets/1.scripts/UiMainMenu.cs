using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UiMainMenu : MonoBehaviour
{
    public GameObject status;
    public GameObject inventory;
    public GameObject Btn;
    void Start()
    {
        
    }

    
    void Update()
    {
        
    }

    public void OnStatus()
    {
        status.SetActive(true);
    }
    public void OnInventory()
    {
        inventory.SetActive(true);
    }
}
