using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotSet : MonoBehaviour
{
    public GameObject SlotPanel;
    public GameObject slot;
    public GameObject[] slots;



    private void OnEnable()
    {
        ISlotSet();
    }
    // Update is called once per frame
    void Update()
    {
        itemLinkslot();
    }

    public void ISlotSet()
    { //슬롯 세팅 ItemSlot Perfabs 생성

        for (int a = 0; a < 20; a++)
        { //20개의 Slot을 생성함
            Instantiate(slot, SlotPanel.transform);
        }
        slots = GameObject.FindGameObjectsWithTag("Slot");
    }


    void itemLinkslot()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (i < PlayerItmeData._playerItmeData.ItemList.Count)
            {
                slots[i].GetComponent<SlotSet>().slotItemSet(PlayerItmeData._playerItmeData.ItemList[i]);
            }
            else slots[i].GetComponent<SlotSet>().itemNull();
        }
        // for (int i = 0; i < PlayerItmeData._playerItmeData.ItemList.Count; i++)
        // {
        //slots[i].GetComponent<SlotSet>().slotItemSet(PlayerItmeData._playerItmeData.ItemList[i]);
        //slots[i].SendMessage("slotItemSet", PlayerItmeData._playerItmeData.ItemList[i]);
        //  }

        // }

    }
}

