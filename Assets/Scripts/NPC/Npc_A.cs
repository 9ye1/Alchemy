using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Npc_A : MonoBehaviour
{
	Npc npc_a;

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            Move.TalkEvent += TalkEventStartSet;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            Move.TalkEvent -= TalkEventStartSet;
        }
    }
    private void Awake()
    {
        
        npc_a = new Npc("포플러");
        npc_a.addNomalText("안녕! 무언가 필요한 것이 있어?");
		npc_a.addNomalText("안녕~ 포션이나 장비가 필요하다면 나에게 이야기해줘!");
		npc_a.addNomalText("안녕! 실험을 하다가 작업실이 폭파되서 당분간은 야외영업이야!");
	}

	void TalkEventStartSet() {
		npc_a.setTalkText();
        Move.TalkEvent -= TalkEventStartSet;
    }
}

