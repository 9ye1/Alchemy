using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemList : MonoBehaviour
{

    public static ItemList itemList;

    
    public static _Item[] stoneItemList = {
        new _Item("불의 크리스탈","불의 크리스탈",1,ItemType.Stone),
        new _Item("철 광석","철 광석",1,ItemType.Stone),
        new _Item("빨간 풀","빨간 풀",1,ItemType.Stone),
    };

    public static _Item[] treeItemList = {
        new _Item("땅의 크리스탈","땅의 크리스탈",1,ItemType.Tree),
        new _Item("고무 수액","고무 수액",1,ItemType.Tree),
        new _Item("원목","원목",1,ItemType.Tree),
    };

    public static _Item[] waterItemList = {
        new _Item("물의 크리스탈","물의 크리스탈",1,ItemType.Water),
        new _Item("물","물",1,ItemType.Water),

    };
    public static _Item[] grassItemList = {
        new _Item("바람의 크리스탈","바람의 크리스탈",1,ItemType.Grass),
        new _Item("파란 풀","파란 풀",1,ItemType.Grass),
        new _Item("거미줄","거미줄",1,ItemType.Grass),
    };

    public static _Item[] makeItemList = {
        new _Item("하급 HP포션","하급 HP포션",1,ItemType.Make),
        new _Item("하급 MP포션","하급 MP포션",1,ItemType.Make),
        new _Item("증류수","증류수",1,ItemType.Make),
        new _Item("철","철",1,ItemType.Make),
        new _Item("은","은",1,ItemType.Make),
        new _Item("가공 목","가공 목",1,ItemType.Make),
        new _Item("안개실","안개실",1,ItemType.Make),
        new _Item("성장 촉진제","성장 촉진제",1,ItemType.Make),
        new _Item("인조 가죽","인조 가죽",1,ItemType.Make),
        new _Item("마력석","마력석",1,ItemType.Make),
        new _Item("단검","단검",1,ItemType.Make),
        new _Item("활","활",1,ItemType.Make),
        new _Item("지팡이","지팡이",1,ItemType.Make)
    };

    private void Awake()
    {
        if (itemList == null) {
            itemList = this;
        }
    }
    public _Item[] getList(string tag) {
        switch (tag)
        {
            case "Stone":
                return stoneItemList;
               
            case "Water":
                return waterItemList;
               
            case "Make":
                return makeItemList;
                
            case "Grass":
                return grassItemList;
                
            case "Tree":
                return treeItemList;
               
            default:
                return null;
               
        }
    }
}
