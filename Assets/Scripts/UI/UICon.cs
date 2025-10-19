using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UICon : MonoBehaviour
{
	public delegate void endTalk();
	public static event endTalk EndTalkEvent;

    public delegate void miniGame();
    public static event miniGame MiniGameEvent;

    public delegate void making();
    public static event making MakingEvent;

    public GameObject TalkPanel;
    public Text Npc_name;
    public Text TalkText;

    public GameObject MiniGamePanel;
    public Image MiniGameTime;
    public Image[] MiniGameImages;
    public GameObject makingPanel;
    public GameObject makingButton;
    public GameObject makingErText;
	private void OnEnable()
	{
		Move.TalkEvent +=TalkUIOpen;
        MiniGame.EndMiniGameSuccessEvent += ExitMiniGame;
        MiniGame.EndMiniGameFailEvent += ExitMiniGame;
    }

    private void Awake()
    {
        MiniGamePanel.SetActive(false);
        TalkPanel.SetActive(false);
    }



    void TalkUIOpen(){
		TalkPanel.SetActive(true);
	}

	public void onclickExitTalkScreen() {
		TalkPanel.SetActive(false);
        makingPanel.SetActive(false);
        makingButton.SetActive(false);
		EndTalkEvent();
	}
    public void showMakingEr() {
        if (makingErText.activeSelf == false)
        {
            makingErText.SetActive(true);
            Invoke("showMakingEr", 1.0f);
        }
        else makingErText.SetActive(false);
    }
    public void setTalkText(string name, string text) {
        Npc_name.text = name;
        TalkText.text = text;
        makingButtonOn();
    }

    public void testMiniGameStart() {
        MiniGamePanel.SetActive(true);
        MiniGameEvent();
    }

    public void makingButtonOn() {
        if (Npc_name.text.Equals("포플러"))
        {
            makingButton.SetActive(true);
        }
        else {
            makingButton.SetActive(false);
        }
    }
    void MiniGameSetImage(Note[] notes) {
        Sprite s;

        for (int i =0; i<notes.Length; i++) {
            MiniGameImages[i].color = Color.white;
            if (notes[i] == Note.DOWN) {
                s = Resources.Load<Sprite>("MiniGames/down");
            } else if (notes[i] == Note.LEFT) {
                s = Resources.Load<Sprite>("MiniGames/left");
            } else if (notes[i] == Note.RIGHT) {
                s = Resources.Load<Sprite>("MiniGames/right");
            }
            else {
                s = Resources.Load<Sprite>("MiniGames/up");
            }
            MiniGameImages[i].sprite = s;
        }
    }
    void MiniGameImages_SetColor(int num) {
        MiniGameImages[num].color = Color.clear;
    }

    void MiniGameTimeSet(float gameTime) {
        if (gameTime > 0)
        {
            MiniGameTime.fillAmount = gameTime / 3.0f;
        }
        else MiniGameTime.fillAmount = 0;
    }
    void ExitMiniGame() {
        MiniGamePanel.SetActive(false);
    }

    public void startMakeingEvent() {
        makingPanel.SetActive(true);
        MakingEvent();
    }

    public void ExitMakingEvent() {
        makingPanel.SetActive(false);
    }
}
