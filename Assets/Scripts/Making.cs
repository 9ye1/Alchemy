using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Making : MonoBehaviour
{
    int ListCount = 0;

    List<Recipe> recipes;

    public Image CItemImage;
    public Image[] thisItemImages;
    public Text ItemNameText;

    private void OnEnable()
    {
        UICon.MakingEvent += resetCount;
    }
    private void Awake()
    {
        recipes = new List<Recipe>();

        recipes.Add(new Recipe( ItemList.makeItemList[0]));
        recipes[0].AddThisItem(new _Item[] { ItemList.stoneItemList[2], ItemList.waterItemList[0], ItemList.waterItemList[1]});

        recipes.Add(new Recipe(ItemList.makeItemList[1]));
        recipes[1].AddThisItem(new _Item[]{ItemList.grassItemList[1],ItemList.waterItemList[0],ItemList.waterItemList[1]});

        recipes.Add(new Recipe(ItemList.makeItemList[2]));
        recipes[2].AddThisItem(new _Item[] {ItemList.stoneItemList[0], ItemList.waterItemList[1]});

        recipes.Add(new Recipe(ItemList.makeItemList[3]));
        recipes[3].AddThisItem(new _Item[] { ItemList.stoneItemList[0], ItemList.stoneItemList[1],ItemList.grassItemList[0]});

        recipes.Add(new Recipe(ItemList.makeItemList[4]));
        recipes[4].AddThisItem(new _Item[] { ItemList.makeItemList[3], ItemList.makeItemList[9], ItemList.grassItemList[1]});

        recipes.Add(new Recipe(ItemList.makeItemList[5]));
        recipes[5].AddThisItem(new _Item[] { ItemList.treeItemList[2], ItemList.treeItemList[0], ItemList.grassItemList[0]});

        recipes.Add(new Recipe(ItemList.makeItemList[6]));
        recipes[6].AddThisItem(new _Item[] { ItemList.grassItemList[2], ItemList.treeItemList[1], ItemList.makeItemList[9] });

        recipes.Add(new Recipe(ItemList.makeItemList[7]));
        recipes[7].AddThisItem(new _Item[] { ItemList.grassItemList[2], ItemList.stoneItemList[2], ItemList.makeItemList[9] });

        recipes.Add(new Recipe(ItemList.makeItemList[8]));
        recipes[8].AddThisItem(new _Item[] { ItemList.makeItemList[6], ItemList.treeItemList[2], ItemList.makeItemList[9] });

        recipes.Add(new Recipe(ItemList.makeItemList[9]));
        recipes[9].AddThisItem(new _Item[] { ItemList.grassItemList[0], ItemList.treeItemList[0], ItemList.stoneItemList[0],ItemList.waterItemList[0]});

        recipes.Add(new Recipe(ItemList.makeItemList[10]));
        recipes[10].AddThisItem(new _Item[] { ItemList.stoneItemList[0], ItemList.grassItemList[0], ItemList.makeItemList[3],ItemList.makeItemList[5],ItemList.makeItemList[8]});

        recipes.Add(new Recipe(ItemList.makeItemList[11]));
        recipes[11].AddThisItem(new _Item[] { ItemList.grassItemList[0], ItemList.makeItemList[6], ItemList.makeItemList[5], ItemList.makeItemList[8] });

        recipes.Add(new Recipe(ItemList.makeItemList[12]));
        recipes[12].AddThisItem(new _Item[] { ItemList.makeItemList[5], ItemList.makeItemList[4], ItemList.makeItemList[5],ItemList.treeItemList[0] });
    }

    private void Update()
    {
        ShowRecipe();
    }


    void resetCount() {
        ListCount = 0;
    }
    void ShowRecipe() {
        CItemImage.sprite = Resources.Load<Sprite>("ItmeImages/" + recipes[ListCount].creativeItem.i_Image);
        ItemNameText.text = recipes[ListCount].creativeItem.i_name;
        for (int i =0; i<5; i++) {
            if (i >= recipes[ListCount].thisItem.Length)
            {
                thisItemImages[i].sprite = Resources.Load<Sprite>("test");
            }
            else {
                thisItemImages[i].sprite = Resources.Load<Sprite>("ItmeImages/" + recipes[ListCount].thisItem[i].i_Image);
            }
        }
    }

    public void onClickthis( )
    {
        foreach (var item in recipes[ListCount].thisItem)
        {
            if (PlayerItmeData._playerItmeData.ItemRemove(item) == false)
            {
                GetComponent<UICon>().showMakingEr();
                return;
            }
        }
        PlayerItmeData._playerItmeData.ItemAdd(recipes[ListCount].creativeItem);
    }

    public void buttonLeft() {
        if (ListCount == 0)
        {
            ListCount = recipes.Count-1;
        }
        else ListCount -= 1;
    }

    public void buttonRight() {
        if (ListCount == recipes.Count-1)
        {
            ListCount = 0;
        }
        else ListCount += 1;
    }
}
