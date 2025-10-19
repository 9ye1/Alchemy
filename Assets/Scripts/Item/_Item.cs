using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum ItemType {
    Stone,Tree,Water,Grass,Make
}
public class _Item 
{
    public string i_name;  //아이템 이름
    public string i_Image;  //이미지 경로
    public int i_count;  //아이템 개수
    public ItemType type;  //아이템 타입

    public _Item(string name,string image, int count, ItemType type) {
        this.i_name = name;
        this.i_Image = image;
        this.i_count = count;
        this.type = type;
    }

    

}
