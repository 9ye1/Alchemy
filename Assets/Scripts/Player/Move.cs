using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Move : MonoBehaviour
{
	public delegate void DelName();
	public static event DelName TalkEvent;

	public Transform camTarget;

    CharacterController CC;
    float z, x;
    float gravity = 0.3f;
    float yAxis = 0f;
    int speed = 5;

	bool isMove;

    Vector3 sumVector, xVector, zVector, yVector;
	private void OnEnable()
	{
		UICon.EndTalkEvent += MoveOn;
        UICon.MiniGameEvent += MoveOff;
        MiniGame.EndMiniGameFailEvent += MoveOn;
        MiniGame.EndMiniGameSuccessEvent += MoveOn;
	}
	void Start()
    {
		isMove = true;
        CC = GetComponent<CharacterController>();
    }
    void Update()
    {
		playerMove();

    }



	void rote(Vector3 v)
	{
		if (z != 0 || x != 0)
		{
			Quaternion q = Quaternion.LookRotation(v);
			float y = q.eulerAngles.y;
			transform.rotation = Quaternion.Euler(new Vector3(0, y, 0));
		}
	}
	void playerMove() {
		if (isMove == true) {
			z = Input.GetAxis("Vertical");
			x = Input.GetAxis("Horizontal");


			zVector = camTarget.transform.forward * speed * Time.deltaTime * z;
			xVector = camTarget.transform.right * speed * Time.deltaTime * x;

			if (CC.isGrounded == true)
			{
				yAxis = 0f;
				if (Input.GetButton("Jump"))
					yAxis = 0.1f;
			}
			else
			{
				yAxis -= gravity * Time.deltaTime;
			}
			yVector = new Vector3(0, yAxis, 0);

			sumVector = xVector + zVector + yVector;
			rote(sumVector);
			//transform.Rotate(0, Input.GetAxis("Mouse X"), 0);
			CC.Move(sumVector);
		}
	}
	private void OnTriggerStay(Collider other)
	{
		if (other.tag == "NPC" && Input.GetMouseButtonDown(0)&&isMove==true) {
			TalkEvent();
            MoveOff();
		}
	}

    public void MoveOff()
    {
        isMove = false;
        UICon.MiniGameEvent -= MoveOff;
    }
	public void MoveOn() {
		isMove = true;
		MiniGame.EndMiniGameFailEvent -= MoveOn;
		MiniGame.EndMiniGameSuccessEvent -= MoveOn;
	}
}