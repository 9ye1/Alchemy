using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Note {
    UP,DOWN,LEFT,RIGHT
}

public class MiniGame : MonoBehaviour
{
    public delegate void EndMiniGame();
    public static event EndMiniGame EndMiniGameSuccessEvent;
    public static event EndMiniGame EndMiniGameFailEvent;


    public GameObject UImgr;

    float Time = 3; //제한시간
    int noteCount = 4; //노트 개수
    int InputCount;

    Note[] gameNote;
    Note[] playerInputNote;

    private void OnEnable()
    {
        UICon.MiniGameEvent += miniGamePlaySet;
    }

    void miniGamePlaySet() {
        Time = 3;
        gameNote = new Note[noteCount];
        playerInputNote = new Note[noteCount];
        InputCount = 0;
        for (int i =0; i<noteCount; i++) {
            gameNote[i] = (Note)UnityEngine.Random.Range(0, 4);
        }
        SendMessage("MiniGameSetImage", gameNote);
        StartCoroutine("TimeUpdate");
    }
    private void Update()
    {
        InputNote();
    }

    IEnumerator TimeUpdate() {
        while (Time > 0) {
            Time -= 0.1f;
            Debug.Log(Time + "초");
            SendMessage("MiniGameTimeSet",Time);
            yield return new WaitForSeconds(0.1f);
        }
        yield return new WaitForSeconds(0.1f);
    }

    
    void InputNote() {
        if (InputCount < noteCount && Time>0 && gameObject.activeSelf == true)
        {
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                playerInputNote[InputCount] = Note.UP;
                imageSetColor();
                InputCount += 1;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                playerInputNote[InputCount] = Note.DOWN;
                imageSetColor();
                InputCount += 1;
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                playerInputNote[InputCount] = Note.LEFT;
                imageSetColor();
                InputCount += 1;
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                playerInputNote[InputCount] = Note.RIGHT;
                imageSetColor();
                InputCount += 1;
            }
        }
        else miniGameCk();
    }

    void imageSetColor() {
        if (gameNote[InputCount]==playerInputNote[InputCount]) {
            SendMessage("MiniGameImages_SetColor",InputCount);
        }
    }

    bool miniGameCk() {
        if (gameNote[0] == playerInputNote[0]&& gameNote[1] == playerInputNote[1]&&
            gameNote[2] == playerInputNote[2]&& gameNote[3] == playerInputNote[3])
            
        {
            EndMiniGameSuccessEvent();
            return true;
        }
        EndMiniGameFailEvent();
        return false;
    }
}
