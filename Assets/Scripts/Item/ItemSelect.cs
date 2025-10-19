using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class itemSelect : MonoBehaviour
{

    public _Item[] thisitem;
    public _Item creativeItem;

    public bool onClickthis()
    {
        foreach (var item in thisitem)
        {
            if (PlayerItmeData._playerItmeData.ItemRemove(item) == false)
            {
                Debug.Log("item이 없습니다.");
                return false;
            }
        }
        PlayerItmeData._playerItmeData.ItemAdd(creativeItem);
        return true;
    }
}
