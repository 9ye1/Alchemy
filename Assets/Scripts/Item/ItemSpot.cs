using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemSpot : MonoBehaviour
{
	bool ck;
	_Item[] items;
	float time;

    public GameObject MiniGamePanel;

	public GameObject UImgr;
    public GameObject particle;
	GameObject particleE;
	public Text itemText;
	public GameObject panel;

	private void Awake()
	{
		//UImgr = GameObject.Find("UImgr");
		//itemText = GameObject.Find("EText").GetComponent<Text>();
		//panel = GameObject.Find("EPanel");

        particleE = Instantiate(particle,transform);
        particleE.transform.localPosition = Vector3.zero;
        particleE.SetActive(false);


    }


    // Start is called before the first frame update
    void Start()
	{
		ck = true;
		items = ItemList.itemList.getList(gameObject.tag);
		particle.SetActive(false);
	}
    


    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player"&&ck == true) {
            particleE.SetActive(false);
        }
        MiniGame.EndMiniGameFailEvent -= MiniGameFailTextSet;
        MiniGame.EndMiniGameSuccessEvent -= MiniGameSuccessAddItem;
    }

    private void OnTriggerStay(Collider other)
	{
		if (other.tag == "Player")
		{
			if (ck == true)
			{
              
                particleE.SetActive(true);
				if (Input.GetMouseButtonDown(0) && MiniGamePanel.activeSelf !=true)
				{
                    MiniGame.EndMiniGameFailEvent += MiniGameFailTextSet;
                    MiniGame.EndMiniGameSuccessEvent += MiniGameSuccessAddItem;

                    this.GetComponent<SphereCollider>().enabled = false;
                    particleE.SetActive(false);

                    UImgr.GetComponent<UICon>().testMiniGameStart();
                    
                    
                }
			}
		}
	}

    void MiniGameSuccessAddItem() {
       PlayerItmeData._playerItmeData.ItemAdd(getRadomItem());
        ck = false;
        Invoke("onCollider", 5f);
        MiniGame.EndMiniGameFailEvent -= MiniGameFailTextSet;
        MiniGame.EndMiniGameSuccessEvent -= MiniGameSuccessAddItem;
       
    }

    void MiniGameFailTextSet() {
         itemText.text = "채집에 실패하였습니다.";
         panel.SetActive(true);
         Invoke("exitText", 2.0f);
         Invoke("onCollider", 5f);
        ck = false;
        MiniGame.EndMiniGameFailEvent -= MiniGameFailTextSet;
        MiniGame.EndMiniGameSuccessEvent -= MiniGameSuccessAddItem;
        
    }

	_Item getRadomItem()
	{
		int i = UnityEngine.Random.Range(0, items.Length);
		itemText.text = items[i].i_name + "을 획득하셨습니다!!!";
		panel.SetActive(true);
		Invoke("exitText", 2.0f);
		return items[i];
	}

	private void exitText()
	{
	panel.SetActive(false);
	}

    private void onCollider()
    {
        ck = true;
        this.GetComponent<SphereCollider>().enabled = true;
        particle.SetActive(true);
    }
}
