using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_OnOff : MonoBehaviour
{
    // Start is called before the first frame update

    private GameObject openButton;

    private GameObject inventoryPanel;
	private void OnEnable()
	{
		Move.TalkEvent +=allOff;
		UICon.EndTalkEvent += closeInventory;
	}
	private void Start()
    {
        openButton = GameObject.Find("OpenB");
        inventoryPanel = GameObject.Find("invenPanel");

        openButton.SetActive(true);
        inventoryPanel.SetActive(false);
    }
    public void onInventory() {
        openButton.SetActive(false);
        inventoryPanel.SetActive(true);
    }

    public void closeInventory() {
        openButton.SetActive(true);
        inventoryPanel.SetActive(false);
    }
	void allOff() {
		openButton.SetActive(false);
		inventoryPanel.SetActive(false);
	}
}
