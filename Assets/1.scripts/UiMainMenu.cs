using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UiMainMenu : MonoBehaviour
{
    public GameObject status;
    public GameObject inventory;
    public GameObject btn;
    public TextMeshProUGUI characterName;
    public TextMeshProUGUI characterLv;
    public Image expBar;
    public TextMeshProUGUI characterDescription;
    void Start()
    {
      
    }

    
    void Update()
    {
        CharactorInformation();
    }
    public void CharactorInformation()
    {
        float maxExp = GameManager.instance.character.totalExp;
        float exp = GameManager.instance.character.exp;
        characterName.text = GameManager.instance.character.name;
        characterLv.text = GameManager.instance.character.lv.ToString();
        expBar.fillAmount = exp / maxExp;
        characterDescription.text = GameManager.instance.character.description;
    }
    public void OnStatus()
    {
        status.SetActive(true);
        btn.SetActive(false);
    }
    public void OnInventory()
    {
        inventory.SetActive(true);
        btn.SetActive(false);
    }

    public void OnStatusBackButtonViewMain()
    {
        status.SetActive(false);
        btn.SetActive(true);
    }
    public void OnInbantoryBackButtonViewMain()
    {
        inventory.SetActive(false);
        btn.SetActive(true);
    }
}
