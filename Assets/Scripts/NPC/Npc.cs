using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Npc
{
    string name;  //NPC의 이름
    List<string> nomalText; //대화하면 처음으로 나오는 대사들 모음

    public Npc(string name) {
        this.name = name;
        nomalText = new List<string>();
    }

    public void addNomalText(string text) {
        nomalText.Add(text);
    }

	public string nomalTextRandom() {
		int i = Random.Range(0, nomalText.Count);
		return nomalText[i];
	}
	public void setTalkText() {
		GameObject.Find("UIMgr").GetComponent<UICon>().setTalkText(name,nomalTextRandom());
	}
}
