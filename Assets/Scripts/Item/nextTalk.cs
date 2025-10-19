using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class nextTalk : MonoBehaviour
{
    public GameObject talkScreen;
    public GameObject itemScreen;
    public void onClickThis()
    {
        talkScreen.SetActive(false);
        itemScreen.SetActive(true);
    }
}
