using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Recipe
{
   public _Item creativeItem; //만들 아이템
    public _Item[] thisItem;    //재료 아이템

    public Recipe(_Item _Item) {
        this.creativeItem = _Item;
    }
    public Recipe(_Item creativeItem,_Item[] thisItems) {
        this.creativeItem = creativeItem;
        thisItem = thisItems;
    }

    public void AddThisItem(_Item[] _Items) {
        thisItem = _Items;
    }

}
