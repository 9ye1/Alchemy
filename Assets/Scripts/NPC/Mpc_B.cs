using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mpc_B : MonoBehaviour
{
    Npc npc_b;


    private void OnTriggerStay(Collider other)
    {
        if (other.tag =="Player") {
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
        npc_b = new Npc("모험가");
        npc_b.addNomalText("좋은 밤이야. 뭐... 여기는 항상 밤이지만...");
        npc_b.addNomalText("항상 모험준비를 하거나 필요한 물건이 있으면 멀리 떨어진 숲 밖의 마을로 가서 사야했는데 이 숲에 연금상점이 생겨서 굉장히 편해졌어. 포션이랑 간단한 장비라고 여기서 구할 수 있는게 어디야.");
        npc_b.addNomalText("크리스탈이라는 물건을 발견한 적이 있어? 크리스탈은 자연의 에테르가 뭉쳐 만들어진 강한 속성의 기운을 담고 있는 원석이야. 아마 이 근처에서는 물,바람,땅,불 속성의 크리스탈을 발견할 수 있을거야.");
        npc_b.addNomalText("아 고기 먹고 싶다.");
        npc_b.addNomalText("이 숲은 가끔 시간이 멈춘 것 같다는 생각을 해.");
        npc_b.addNomalText("가끔 이 숲을 돌아다니다 보면 물건 배달을 원하는 모험가들이 있을거야. 부탁을 들어주면 좋은 재료를 받을 수도 있을껄?");
        npc_b.addNomalText("모닥불 앞에서 잠깐 쉬었다가 가.");
        npc_b.addNomalText("'마력석'에 대해서 알고 있어? 강력한 에테르가 뭉쳐진 물건이라 강력한 마법처럼 에테르가 많이 필요한 일을 할 때 사용하는 것이라고해. 이 근처 상점의 주인장은 물건의 '특성'을 다른 물건에 부여할 때 사용한다더군.");
        npc_b.addNomalText("이 근처에서 신비한 던전이 발견되었다는 소문이 있어. 나도 한참을 찾아보았지만 발견하지 못했어. 역시 헛소문인가?");
    }

    void TalkEventStartSet()
    {
        npc_b.setTalkText();
        Move.TalkEvent -= TalkEventStartSet;
    }

}
