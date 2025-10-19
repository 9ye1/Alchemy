using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerItmeData : MonoBehaviour
{
    // Start is called before the first frame update

    public List<_Item> ItemList = new List<_Item>();
	public static PlayerItmeData _playerItmeData;

	private void Awake()
	{
		_playerItmeData = this;

    }

    private void Update()
    {
        ckItmeCount();
    }

    public bool ItemAdd(string i_name,string i_Image, int i_count,ItemType itemType) {
        for (int i =0; i<ItemList.Count; i++) {
            if (ItemList[i].i_name.Equals(i_name) && ItemList[i].type.Equals(itemType)) {
                ItemList[i].i_count += i_count;
                return false;
            }
        }
        ItemList.Add(new _Item(i_name, i_Image, i_count, itemType));
        return true;
    }

    public bool ItemAdd(_Item item) {
        for (int i = 0; i < ItemList.Count; i++)
        {
            if (ItemList[i].i_name.Equals(item.i_name)&& ItemList[i].type.Equals(item.type))
            {
                ItemList[i].i_count += 1;
                return false;
            }
        }
        ItemList.Add(item);
        return true;
    }
    public void ckItmeCount() {
        ItemList.RemoveAll( itme => itme.i_count<=0);
    }
    public bool ItemRemove(_Item item)
    {
        if (_playerItmeData.ItemList.Count <= 0)
        {
            return false;
        }
        else
        {
            for (int i = 0; i < _playerItmeData.ItemList.Count; i++)
            {
                if (_playerItmeData.ItemList[i].i_name.Equals(item.i_name) && _playerItmeData.ItemList[i].type.Equals(item.type))
                {
                    if (_playerItmeData.ItemList[i].i_count > 0)
                    {
                        _playerItmeData.ItemList[i].i_count -= 1;
                        return true;
                    }
                    
                }
            }
            return false;
        }
    }
}
