using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlotSet : MonoBehaviour
{
    _Item item;
    public GameObject image;
    public GameObject countText;
    
    public void slotItemSet(_Item item) {
        this.item = item;
    }

    public void itemNull()
    {
        if (item !=null) {
            item = null;
            Debug.Log(item);
        }
    }

    void Slot_set() {
        if (item != null)
        {
            image.GetComponent<Image>().sprite =
                 Resources.Load<Sprite>("ItmeImages/" + item.i_Image);
            countText.GetComponent<Text>().text = item.i_count.ToString();
        }
        else {
            image.GetComponent<Image>().sprite = Resources.Load<Sprite>("test");
            countText.GetComponent<Text>().text = "";
        }
    }
 
    void Update()
    {
        Slot_set();
    }
}
